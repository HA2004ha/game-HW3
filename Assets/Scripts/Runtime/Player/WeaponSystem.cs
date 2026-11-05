using System.Collections.Generic;
using UnityEngine;

namespace ChickenStorm
{
    /// <summary>
    /// Primary weapon: reads the fire action, picks the WeaponDataSO that
    /// matches the current power level and launches its bullet pattern.
    /// </summary>
    public sealed class WeaponSystem : MonoBehaviour
    {
        public WeaponDataSO[] weapons = new WeaponDataSO[3];
        public float muzzleY = 0.9f;

        private ShipControls controls;
        private float cooldownUntil;

        private void Awake()
        {
            controls = GetComponentInParent<ShipControls>();
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Phase != GamePhase.Playing || controls == null) return;

            if (controls.FireHeld() && Time.time >= cooldownUntil)
            {
                Fire(gm.PowerLevel);
            }
        }

        public void Fire(int powerLevel)
        {
            var weapon = CurrentWeapon(powerLevel);
            if (weapon == null || weapon.projectilePrefab == null) return;

            cooldownUntil = Time.time + weapon.fireInterval;
            var origin = (Vector2)transform.position + Vector2.up * muzzleY;
            var pool = ObjectPool.For(weapon.projectilePrefab);

            switch (weapon.pattern)
            {
                case WeaponPattern.Single:
                    Launch(pool, origin, Vector2.up, weapon);
                    break;
                case WeaponPattern.Dual:
                    Launch(pool, origin + Vector2.left * 0.38f, Vector2.up, weapon);
                    Launch(pool, origin + Vector2.right * 0.38f, Vector2.up, weapon);
                    break;
                default: // Spread
                    var half = weapon.spreadDegrees * 0.5f;
                    Launch(pool, origin, Rotate(Vector2.up, -half), weapon);
                    Launch(pool, origin, Vector2.up, weapon);
                    Launch(pool, origin, Rotate(Vector2.up, half), weapon);
                    break;
            }

            GameEvents.RaiseSound(weapon.pattern == WeaponPattern.Spread ? "shoot_spread" : "shoot");
        }

        public WeaponDataSO CurrentWeapon(int powerLevel)
        {
            var index = Mathf.Clamp(powerLevel - 1, 0, weapons.Length - 1);
            return weapons != null && weapons.Length > index ? weapons[index] : null;
        }

        private static Vector2 Rotate(Vector2 v, float degrees) =>
            Quaternion.Euler(0f, 0f, degrees) * v;

        private void Launch(ObjectPool pool, Vector2 pos, Vector2 dir, WeaponDataSO weapon)
        {
            var go = pool.Get(pos, Quaternion.identity);
            var bullet = go.GetComponent<Bullet>();
            bullet.SourcePrefab = weapon.projectilePrefab;
            if (weapon.projectileSprite != null)
                go.GetComponent<SpriteRenderer>().sprite = weapon.projectileSprite;
            bullet.Launch(dir.normalized * weapon.projectileSpeed, weapon.damage);
        }
    }

}
