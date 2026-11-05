using UnityEditor;
using UnityEngine;
using UnityEngine.U2D;

namespace ChickenStorm.EditorTools
{
    /// <summary>
    /// Builds every pooled prefab: sprites, colliders, kinematic bodies and
    /// the matching runtime component, saved under Assets/Prefabs.
    /// </summary>
    public static class ChickenPrefabs
    {
        public const string PrefabRoot = "Assets/Prefabs";
        public const string MatRoot = "Assets/Materials";

        public static GameObject Load(string name) =>
            AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabRoot}/{name}.prefab");

        public static void BuildAll()
        {
            PixelArt.EnsureFolder(PrefabRoot);
            PixelArt.EnsureFolder(MatRoot);

            var speckMat = SpeckMaterial();

            Projectile("Bullet");
            Projectile("Egg");
            Chicken("ChickenLayer", "layer", 0.95f, 0.85f);
            Chicken("ChickenJetpack", "jetpack", 0.95f, 0.85f);
            Chicken("ChickenGem", "gem", 0.95f, 0.85f);
            Chicken("ChickenMecha", "mecha", 1.05f, 0.95f);
            Chicken("ChickenSpace", "space", 0.95f, 0.95f);
            Chicken("ChickenTank", "tank", 1.2f, 1.1f);
            Chicken("ChickenHelper", "helper", 0.65f, 0.6f);
            Boss("BossOverlord");
            Asteroid("Asteroid");
            Pickup("GiftBox", "gift", true);
            Pickup("FoodDrumstick", "drumstick", false);
            Pickup("FoodBurger", "burger", false);
            Shockwave("ShockwaveFx");
            Burst("FeathersFx", speckMat, new Color(1f, 0.98f, 0.92f), 40, 0.5f, 2.2f, 1.1f);
            Burst("ExplosionFx", speckMat, new Color(1f, 0.6f, 0.2f), 60, 0.4f, 3.6f, 0.3f);
            Burst("ShatterFx", speckMat, new Color(0.92f, 0.9f, 0.82f), 28, 0.35f, 2.8f, 1.6f);
            ExhaustPrefab();
            WireWeaponProjectiles();
        }

        /// <summary>
        /// The bullet prefab and its art live in the weapon data, not in the
        /// ship's scene wiring, so a new tier can ship its own projectile.
        /// </summary>
        private static void WireWeaponProjectiles()
        {
            var bullet = Load("Bullet");
            var sprite = bullet.GetComponent<SpriteRenderer>().sprite;
            for (var i = 1; i <= 3; i++)
            {
                var weapon = ChickenData.Weapon(i);
                weapon.projectilePrefab = bullet;
                weapon.projectileSprite = sprite;
                EditorUtility.SetDirty(weapon);
            }
        }

        // ------------------------------------------------------------------ pieces

        private static GameObject New(string name)
        {
            var go = new GameObject(name);
            return go;
        }

        private static SpriteRenderer Visual(GameObject go, Sprite sprite)
        {
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingLayerName = "Default";
            return sr;
        }

        private static Rigidbody2D Body(GameObject go)
        {
            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            return rb;
        }

        private static void Save(GameObject go, string name)
        {
            var path = $"{PrefabRoot}/{name}.prefab";
            PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
        }

        private static void SetTag(GameObject go, string tag)
        {
            go.tag = tag;
        }

        private static void Projectile(string name)
        {
            var go = New(name);
            var sprite = name == "Bullet"
                ? ChickenArt.Load("Shot", "bullet")
                : ChickenArt.Load("Shot", "egg");
            Visual(go, sprite);
            Body(go);

            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = name == "Bullet" ? 0.14f : 0.22f;

            if (name == "Bullet")
            {
                // A soft halo behind the core: the glow the lasers need cannot
                // rely on Bloom, whose shader does not reach the player.
                var halo = new GameObject("Glow");
                halo.transform.SetParent(go.transform, false);
                halo.transform.localPosition = new Vector3(0f, 0.25f, 0f);
                halo.transform.localScale = new Vector3(1.7f, 2.2f, 1f);
                var haloRenderer = halo.AddComponent<SpriteRenderer>();
                haloRenderer.sprite = sprite;
                haloRenderer.color = new Color(1f, 0.78f, 0.3f, 0.45f);
                haloRenderer.sortingOrder = -1;

                go.AddComponent<Bullet>();
                SetTag(go, "Projectile");
            }
            else
            {
                go.AddComponent<EggProjectile>();
                SetTag(go, "EnemyShot");
            }

            Save(go, name);
        }

        private static void Chicken(string name, string spriteName, float cx, float cy)
        {
            var go = New(name);
            Visual(go, ChickenArt.Load("Chicken", spriteName));
            Body(go);

            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(cx, cy);

            go.AddComponent<EnemyChicken>();
            SetTag(go, "EnemyBody");
            Save(go, name);
        }

        private static void Boss(string name)
        {
            var go = New(name);
            Visual(go, ChickenArt.Load("Chicken", "boss"));
            Body(go);

            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(3.2f, 2.8f);

            go.AddComponent<BossController>();
            SetTag(go, "Boss");
            Save(go, name);
        }

        private static void Asteroid(string name)
        {
            var go = New(name);
            Visual(go, ChickenArt.Load("Hazard", "asteroid"));
            Body(go);

            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.7f;

            go.AddComponent<Asteroid>();
            SetTag(go, "Asteroid");
            Save(go, name);
        }

        private static void Pickup(string name, string spriteName, bool weaponGift)
        {
            var go = New(name);
            Visual(go, ChickenArt.Load("Pickup", spriteName));
            Body(go);

            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.35f;

            var pickup = go.AddComponent<Pickup>();
            pickup.isWeaponGift = weaponGift;
            go.AddComponent<FallingDrift>();
            SetTag(go, "Pickup");
            Save(go, name);
        }

        private static void Shockwave(string name)
        {
            var go = New(name);
            var sr = Visual(go, ChickenArt.Load("Fx", "ring"));
            sr.color = new Color(1f, 1f, 1f, 0.9f);
            sr.sortingOrder = 20;
            go.AddComponent<Shockwave>();
            Save(go, name);
        }

        private static void ExhaustPrefab()
        {
            var go = New("EngineExhaustFx");
            var ps = go.AddComponent<ParticleSystem>();

            var main = ps.main;
            main.playOnAwake = true;
            main.loop = true;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.12f, 0.26f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.4f, 2.6f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.1f, 0.22f);
            main.startColor = new Color(1f, 0.6f, 0.2f, 0.9f);
            main.maxParticles = 64;
            main.gravityModifier = 0f;

            var emission = ps.emission;
            emission.rateOverTime = 46f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 14f;
            shape.radius = 0.06f;

            // The ship noses up, so the plume has to leave pointing down.
            go.transform.localRotation = Quaternion.Euler(180f, 0f, 0f);

            var colorOverLifetime = ps.colorOverLifetime;
            colorOverLifetime.enabled = true;
            var fade = new Gradient();
            fade.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(new Color(1f, 0.35f, 0.1f), 1f) },
                new[] { new GradientAlphaKey(0.9f, 0f), new GradientAlphaKey(0f, 1f) });
            colorOverLifetime.color = new ParticleSystem.MinMaxGradient(fade);

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.material = SpeckMaterial();
            renderer.sortingOrder = -2;

            Save(go, "EngineExhaustFx");
        }

        /// <summary>Drops the looping exhaust flame under a freshly built ship.</summary>
        public static void AttachExhaust(Transform ship)
        {
            var fx = (GameObject)PrefabUtility.InstantiatePrefab(Load("EngineExhaustFx"));
            fx.name = "EngineExhaust";
            fx.transform.SetParent(ship, false);
            fx.transform.localPosition = new Vector3(0f, -0.52f, 0f);
        }

        private static void Burst(string name, Material mat, Color color, int maxParticles,
            float lifetime, float speed, float gravity)
        {
            var go = New(name);
            var ps = go.AddComponent<ParticleSystem>();

            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifetime * 0.6f, lifetime);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.4f, speed);
            main.startSize = new ParticleSystem.MinMaxCurve(0.18f, 0.42f);
            main.startColor = color;
            main.maxParticles = maxParticles;
            main.gravityModifier = gravity;

            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)(maxParticles / 2)) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.25f;

            var colorOver = ps.colorOverLifetime;
            colorOver.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 1f), new GradientAlphaKey(0.7f, 0.6f), new GradientAlphaKey(1f, 0f) });
            colorOver.color = new ParticleSystem.MinMaxGradient(grad);

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.material = mat;
            renderer.sortingOrder = 30;

            go.AddComponent<AutoRelease>().lifetime = lifetime + 0.4f;
            Save(go, name);
        }

        private static Material SpeckMaterial()
        {
            var path = $"{MatRoot}/Speck.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat != null) return mat;

            var shader = Shader.Find("Sprites/Default");
            mat = new Material(shader);
            var speck = ChickenArt.Load("Fx", "speck");
            mat.mainTexture = speck != null ? speck.texture : null;
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }
    }
}
