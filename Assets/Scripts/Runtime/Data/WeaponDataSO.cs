using UnityEngine;

namespace ChickenStorm
{
    /// <summary>
    /// One primary-weapon tier. Power level 1..3 indexes the weapons array
    /// the ship controller carries.
    /// </summary>
    [CreateAssetMenu(fileName = "WeaponData", menuName = "ChickenStorm/Weapon Data")]
    public sealed class WeaponDataSO : ScriptableObject
    {
        public string weaponName = "Pea Shooter";
        public WeaponPattern pattern = WeaponPattern.Single;
        public int shots = 1;
        public float spreadDegrees = 0f;
        public float fireInterval = 0.28f;
        public int damage = 1;
        public float projectileSpeed = 14f;
        public Sprite projectileSprite;
        public GameObject projectilePrefab;
    }
}
