using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace ChickenStorm.EditorTools
{
    /// <summary>
    /// Every sprite in Chicken Storm is painted here with the software pixel
    /// buffer, so the repository ships with no third-party art and the whole
    /// look can be regenerated from one menu item.
    /// </summary>
    public static class ChickenArt
    {
        public const string ArtRoot = "Assets/Art";
        private const string ChickenDir = ArtRoot + "/Chicken";
        private const string ShipDir = ArtRoot + "/Ship";
        private const string ShotDir = ArtRoot + "/Shot";
        private const string HazardDir = ArtRoot + "/Hazard";
        private const string PickupDir = ArtRoot + "/Pickup";
        private const string FxDir = ArtRoot + "/Fx";
        private const string SkyDir = ArtRoot + "/Sky";
        private const string UiDir = ArtRoot + "/Ui";

        /// <summary>
        /// Sprites live under <see cref="PixelArt.SpriteRoot"/>, so the
        /// short folder names the builders pass here are relative to it. A
        /// miss is fatal for the look of the game: a SpriteRenderer with a
        /// null sprite draws nothing at all.
        /// </summary>
        public static Sprite Load(string folder, string name)
        {
            var path = PixelArt.SpriteRoot + "/" + folder + "/" + name + ".png";
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) Debug.LogError("[chickenstorm] no sprite at " + path);
            return sprite;
        }

        public static void BuildAll()
        {
            var center = new Vector2(0.5f, 0.5f);

            // ---------------------------------------------------------------- ship
            var ship = new PixelCanvas(48, 40);
            DrawShip(ship);
            Save(ShipDir, "ship", ship, center);

            // ---------------------------------------------------------------- chickens
            Save(ChickenDir, "layer", Hen(40, 36, new Color(0.96f, 0.95f, 0.92f), new Color(0.82f, 0.80f, 0.76f)), center);
            Save(ChickenDir, "jetpack", JetpackHen(), center);
            Save(ChickenDir, "gem", GemHen(), center);
            Save(ChickenDir, "mecha", MechaHen(), center);
            Save(ChickenDir, "space", SpaceHen(), center);
            Save(ChickenDir, "tank", TankHen(), center);
            Save(ChickenDir, "helper", HelperChick(), center);
            Save(ChickenDir, "boss", BossHen(), center);

            // ---------------------------------------------------------------- shots and hazards
            Save(ShotDir, "egg", Egg(), center);
            Save(ShotDir, "bullet", Bullet(), center);
            Save(HazardDir, "asteroid", Asteroid(), center);

            // ---------------------------------------------------------------- pickups
            Save(PickupDir, "gift", GiftBox(), center);
            Save(PickupDir, "drumstick", Drumstick(), center);
            Save(PickupDir, "burger", Burger(), center);

            // ---------------------------------------------------------------- fx and sky
            Save(FxDir, "ring", ShockRing(), center);
            Save(FxDir, "speck", Speck(), center);
            Save(SkyDir, "stars_dim", StarTile(256, 90, 1, 0.55f, 11), center);
            Save(SkyDir, "stars_bright", StarTile(256, 34, 2, 1f, 77), center);

            // ---------------------------------------------------------------- ui icons
            Save(UiDir, "heart", Heart(), center);
            Save(UiDir, "missile", MissileIcon(), center);
        }

        private static void Save(string folder, string name, PixelCanvas canvas, Vector2 pivot)
        {
            PixelArt.Save(Rel(folder), name, canvas, pivot);
        }

        private static string Rel(string folder) => folder.Substring(ArtRoot.Length + 1);

        // ------------------------------------------------------------------ pieces

        private static void DrawShip(PixelCanvas c)
        {
            var hull = new Color(0.86f, 0.89f, 0.96f);
            var hullDark = new Color(0.45f, 0.50f, 0.62f);
            var wing = new Color(0.92f, 0.36f, 0.28f);
            var glass = new Color(0.35f, 0.85f, 0.98f);

            var leftWing = new List<Vector2>
            {
                new Vector2(26, 16), new Vector2(4, 2), new Vector2(4, 8), new Vector2(20, 18)
            };
            var rightWing = new List<Vector2>
            {
                new Vector2(22, 16), new Vector2(44, 2), new Vector2(44, 8), new Vector2(28, 18)
            };
            c.FillPolygon(leftWing, wing);
            c.FillPolygon(rightWing, wing);

            var body = new List<Vector2>
            {
                new Vector2(24, 39), new Vector2(29, 26), new Vector2(28, 8),
                new Vector2(20, 8), new Vector2(19, 26)
            };
            c.FillPolygon(body, hull);
            c.FillRect(20, 8, 8, 2, hullDark);
            c.FillEllipse(24, 27, 3, 5, glass);
            c.FillEllipse(24, 28, 2, 3, new Color(0.75f, 0.95f, 1f));

            var flame = new List<Vector2>
            {
                new Vector2(21, 8), new Vector2(27, 8), new Vector2(24, 1)
            };
            c.FillPolygon(flame, new Color(1f, 0.55f, 0.15f));
            c.FillPolygon(flame, new Color(1f, 0.85f, 0.4f));
            c.FillRect(23, 2, 2, 4, new Color(1f, 0.9f, 0.6f));
        }

        private static PixelCanvas Hen(int w, int h, Color body, Color wingColor)
        {
            var c = new PixelCanvas(w, h);
            var outline = new Color(body.r * 0.55f, body.g * 0.55f, body.b * 0.55f, 1f);
            var comb = new Color(0.90f, 0.20f, 0.22f);
            var beak = new Color(0.98f, 0.66f, 0.18f);

            void BuildHen(float s)
            {
                var cx = w * 0.5f;
                c.FillEllipse((int)cx, (int)(16 * s), (int)(13 * s), (int)(12 * s), outline);
                c.FillEllipse((int)cx, (int)(16 * s), (int)(12 * s), (int)(11 * s), body);
                c.FillEllipse((int)cx, (int)(26 * s), (int)(9 * s), (int)(8 * s), outline);
                c.FillEllipse((int)cx, (int)(26 * s), (int)(8 * s), (int)(7 * s), body);

                c.FillEllipse((int)(cx - 19 * s), (int)(17 * s), (int)(4 * s), (int)(8 * s), wingColor);
                c.FillEllipse((int)(cx + 19 * s), (int)(17 * s), (int)(4 * s), (int)(8 * s), wingColor);

                c.FillCircle((int)(cx - 4 * s), (int)(33 * s), (int)(3 * s), comb);
                c.FillCircle((int)cx, (int)(34 * s), (int)(3 * s), comb);
                c.FillCircle((int)(cx + 4 * s), (int)(33 * s), (int)(3 * s), comb);

                c.FillCircle((int)(cx - 4 * s), (int)(27 * s), (int)(2 * s), Color.black);
                c.FillCircle((int)(cx + 4 * s), (int)(27 * s), (int)(2 * s), Color.black);
                c.Set((int)(cx - 4 * s), (int)(28 * s), Color.white);
                c.Set((int)(cx + 4 * s), (int)(28 * s), Color.white);

                var beakPoly = new List<Vector2>
                {
                    new Vector2(cx - 3 * s, 23 * s), new Vector2(cx + 3 * s, 23 * s), new Vector2(cx, 19 * s)
                };
                c.FillPolygon(beakPoly, beak);

                c.FillRect((int)(cx - 6 * s), (int)(4 * s), (int)(2 * s), (int)(4 * s), beak);
                c.FillRect((int)(cx + 4 * s), (int)(4 * s), (int)(2 * s), (int)(4 * s), beak);
                c.FillRect((int)(cx - 8 * s), (int)(2 * s), (int)(5 * s), (int)(3 * s), beak);
                c.FillRect((int)(cx + 3 * s), (int)(2 * s), (int)(5 * s), (int)(3 * s), beak);
            }

            BuildHen(w / 40f);
            return c;
        }

        private static PixelCanvas JetpackHen()
        {
            var c = Hen(40, 40, new Color(0.78f, 0.55f, 0.32f), new Color(0.62f, 0.42f, 0.22f));
            var pack = new Color(0.45f, 0.48f, 0.55f);
            c.FillRoundRect(1, 10, 6, 16, 2, pack);
            c.FillRoundRect(33, 10, 6, 16, 2, pack);
            c.FillPolygon(new List<Vector2> { new Vector2(2, 10), new Vector2(6, 10), new Vector2(4, 3) },
                new Color(1f, 0.5f, 0.1f));
            c.FillPolygon(new List<Vector2> { new Vector2(34, 10), new Vector2(38, 10), new Vector2(36, 3) },
                new Color(1f, 0.5f, 0.1f));
            return c;
        }

        private static PixelCanvas GemHen()
        {
            var c = Hen(40, 36, new Color(0.78f, 0.62f, 0.92f), new Color(0.60f, 0.42f, 0.80f));
            var gem = new Color(0.20f, 0.90f, 0.95f);
            c.FillPolygon(new List<Vector2>
            {
                new Vector2(20, 20), new Vector2(25, 15), new Vector2(20, 8), new Vector2(15, 15)
            }, gem);
            c.FillPolygon(new List<Vector2>
            {
                new Vector2(20, 18), new Vector2(23, 15), new Vector2(20, 10), new Vector2(17, 15)
            }, new Color(0.75f, 1f, 1f));
            return c;
        }

        private static PixelCanvas MechaHen()
        {
            var c = Hen(44, 40, new Color(0.62f, 0.66f, 0.72f), new Color(0.40f, 0.44f, 0.50f));
            c.FrameRect(8, 8, 28, 16, new Color(0.25f, 0.28f, 0.33f));
            c.FillRect(10, 12, 24, 2, new Color(0.30f, 0.33f, 0.38f));
            c.FillRect(10, 18, 24, 2, new Color(0.30f, 0.33f, 0.38f));
            c.Line(new Vector2(22, 34), new Vector2(22, 39), 1, new Color(0.30f, 0.33f, 0.38f));
            c.FillCircle(22, 39, 1, new Color(1f, 0.3f, 0.2f));
            c.FillCircle(16, 28, 2, new Color(1f, 0.2f, 0.2f));
            c.FillCircle(28, 28, 2, new Color(1f, 0.2f, 0.2f));
            return c;
        }

        private static PixelCanvas SpaceHen()
        {
            var c = Hen(40, 40, new Color(0.55f, 0.85f, 0.50f), new Color(0.38f, 0.68f, 0.36f));
            var glass = new Color(0.65f, 0.85f, 1f, 0.45f);
            for (var y = 18; y <= 36; y++)
            for (var x = 10; x <= 30; x++)
            {
                var dx = x - 20;
                var dy = y - 27;
                var r2 = dx * dx + dy * dy;
                if (r2 <= 100 && r2 >= 78) c.Set(x, y, glass);
            }
            c.Line(new Vector2(20, 37), new Vector2(20, 39), 1, new Color(1f, 0.4f, 0.4f));
            c.FillCircle(20, 39, 1, new Color(1f, 0.8f, 0.3f));
            return c;
        }

        private static PixelCanvas TankHen()
        {
            var c = Hen(48, 44, new Color(0.92f, 0.60f, 0.25f), new Color(0.72f, 0.42f, 0.16f));
            c.FillRect(10, 14, 28, 3, new Color(0.45f, 0.28f, 0.12f));
            c.FillRect(10, 20, 28, 3, new Color(0.45f, 0.28f, 0.12f));
            c.FillCircle(12, 15, 1, new Color(0.85f, 0.85f, 0.9f));
            c.FillCircle(36, 15, 1, new Color(0.85f, 0.85f, 0.9f));
            c.FillCircle(12, 21, 1, new Color(0.85f, 0.85f, 0.9f));
            c.FillCircle(36, 21, 1, new Color(0.85f, 0.85f, 0.9f));
            return c;
        }

        private static PixelCanvas HelperChick()
        {
            var c = new PixelCanvas(28, 26);
            var body = new Color(0.99f, 0.90f, 0.40f);
            c.FillEllipse(14, 11, 9, 8, new Color(0.80f, 0.66f, 0.20f));
            c.FillEllipse(14, 11, 8, 7, body);
            c.FillEllipse(14, 19, 6, 5, body);
            c.FillCircle(11, 20, 1, Color.black);
            c.FillCircle(17, 20, 1, Color.black);
            c.FillPolygon(new List<Vector2>
            {
                new Vector2(12, 17), new Vector2(16, 17), new Vector2(14, 14)
            }, new Color(0.98f, 0.66f, 0.18f));
            c.FillRect(6, 4, 3, 4, new Color(0.86f, 0.72f, 0.25f));
            c.FillRect(19, 4, 3, 4, new Color(0.86f, 0.72f, 0.25f));
            return c;
        }

        private static PixelCanvas BossHen()
        {
            var c = new PixelCanvas(100, 90);
            var body = new Color(0.98f, 0.97f, 0.94f);
            var outline = new Color(0.62f, 0.60f, 0.55f);
            var comb = new Color(0.90f, 0.20f, 0.22f);
            var gold = new Color(0.98f, 0.80f, 0.20f);

            c.FillEllipse(50, 40, 32, 28, outline);
            c.FillEllipse(50, 40, 30, 26, body);
            c.FillEllipse(50, 66, 20, 17, outline);
            c.FillEllipse(50, 66, 18, 15, body);
            c.FillEllipse(20, 42, 10, 18, new Color(0.84f, 0.82f, 0.78f));
            c.FillEllipse(80, 42, 10, 18, new Color(0.84f, 0.82f, 0.78f));

            c.FillCircle(40, 82, 5, comb);
            c.FillCircle(50, 84, 5, comb);
            c.FillCircle(60, 82, 5, comb);

            var crown = new List<Vector2>
            {
                new Vector2(34, 76), new Vector2(34, 86), new Vector2(42, 80),
                new Vector2(50, 88), new Vector2(58, 80), new Vector2(66, 86), new Vector2(66, 76)
            };
            c.FillPolygon(crown, gold);
            c.FillCircle(50, 80, 2, new Color(0.30f, 0.70f, 1f));

            c.FillCircle(42, 66, 3, new Color(0.95f, 0.25f, 0.20f));
            c.FillCircle(58, 66, 3, new Color(0.95f, 0.25f, 0.20f));
            c.FillPolygon(new List<Vector2>
            {
                new Vector2(44, 58), new Vector2(56, 58), new Vector2(50, 48)
            }, new Color(0.98f, 0.66f, 0.18f));

            c.FillRect(38, 8, 6, 8, new Color(0.80f, 0.60f, 0.20f));
            c.FillRect(56, 8, 6, 8, new Color(0.80f, 0.60f, 0.20f));
            return c;
        }

        private static PixelCanvas Egg()
        {
            var c = new PixelCanvas(16, 20);
            var shell = new Color(0.98f, 0.94f, 0.82f);
            c.FillEllipse(8, 10, 6, 9, new Color(0.72f, 0.66f, 0.52f));
            c.FillEllipse(8, 10, 5, 8, shell);
            c.FillEllipse(7, 13, 2, 3, Color.white);
            return c;
        }

        private static PixelCanvas Bullet()
        {
            var c = new PixelCanvas(8, 16);
            c.FillRoundRect(2, 0, 4, 16, 2, new Color(1f, 0.85f, 0.25f));
            c.FillRect(3, 2, 2, 12, Color.white);
            return c;
        }

        private static PixelCanvas Asteroid()
        {
            var c = new PixelCanvas(44, 42);
            var rock = new Color(0.58f, 0.55f, 0.52f);
            var dark = new Color(0.36f, 0.34f, 0.32f);
            c.FillPolygon(new List<Vector2>
            {
                new Vector2(22, 40), new Vector2(8, 34), new Vector2(2, 20), new Vector2(10, 6),
                new Vector2(26, 2), new Vector2(40, 10), new Vector2(42, 26), new Vector2(32, 38)
            }, dark);
            c.FillPolygon(new List<Vector2>
            {
                new Vector2(22, 38), new Vector2(10, 32), new Vector2(5, 20), new Vector2(12, 9),
                new Vector2(26, 5), new Vector2(37, 12), new Vector2(39, 25), new Vector2(30, 35)
            }, rock);
            c.FillCircle(16, 24, 4, dark);
            c.FillCircle(28, 14, 3, dark);
            c.FillCircle(30, 28, 2, dark);
            c.FillCircle(15, 23, 2, new Color(0.48f, 0.45f, 0.42f));
            return c;
        }

        private static PixelCanvas GiftBox()
        {
            var c = new PixelCanvas(26, 26);
            c.FillRoundRect(2, 2, 22, 20, 3, new Color(0.85f, 0.22f, 0.30f));
            c.FillRect(11, 2, 4, 20, new Color(0.98f, 0.82f, 0.25f));
            c.FillRect(2, 10, 22, 4, new Color(0.98f, 0.82f, 0.25f));
            c.FillCircle(9, 22, 3, new Color(0.98f, 0.82f, 0.25f));
            c.FillCircle(17, 22, 3, new Color(0.98f, 0.82f, 0.25f));
            c.FillCircle(13, 23, 2, new Color(0.85f, 0.66f, 0.15f));
            return c;
        }

        private static PixelCanvas Drumstick()
        {
            var c = new PixelCanvas(20, 22);
            c.FillEllipse(11, 15, 6, 5, new Color(0.78f, 0.45f, 0.20f));
            c.FillEllipse(11, 15, 5, 4, new Color(0.90f, 0.58f, 0.28f));
            c.FillRect(6, 4, 3, 10, new Color(0.96f, 0.94f, 0.88f));
            c.FillCircle(4, 4, 2, new Color(0.96f, 0.94f, 0.88f));
            c.FillCircle(8, 3, 2, new Color(0.96f, 0.94f, 0.88f));
            return c;
        }

        private static PixelCanvas Burger()
        {
            var c = new PixelCanvas(24, 18);
            c.FillRoundRect(2, 10, 20, 7, 4, new Color(0.92f, 0.68f, 0.32f));
            c.FillRect(3, 8, 18, 2, new Color(0.55f, 0.85f, 0.35f));
            c.FillRect(2, 6, 20, 2, new Color(0.45f, 0.26f, 0.14f));
            c.FillRoundRect(2, 0, 20, 6, 3, new Color(0.95f, 0.75f, 0.40f));
            c.Set(8, 3, Color.white);
            c.Set(13, 2, Color.white);
            c.Set(17, 4, Color.white);
            return c;
        }

        private static PixelCanvas ShockRing()
        {
            var c = new PixelCanvas(64, 64);
            for (var y = 0; y < 64; y++)
            for (var x = 0; x < 64; x++)
            {
                var dx = x - 31.5f;
                var dy = y - 31.5f;
                var r = Mathf.Sqrt(dx * dx + dy * dy);
                if (r > 26f && r < 31f)
                {
                    var a = 1f - Mathf.Abs(r - 28.5f) / 2.5f;
                    c.Set(x, y, new Color(1f, 0.95f, 0.8f, Mathf.Clamp01(a)));
                }
            }
            return c;
        }

        private static PixelCanvas Speck()
        {
            var c = new PixelCanvas(8, 8);
            for (var y = 0; y < 8; y++)
            for (var x = 0; x < 8; x++)
            {
                var dx = x - 3.5f;
                var dy = y - 3.5f;
                var r = Mathf.Sqrt(dx * dx + dy * dy);
                c.Set(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(1f - r / 4f)));
            }
            return c;
        }

        private static PixelCanvas StarTile(int size, int count, int maxDot, float brightness, int seed)
        {
            var c = new PixelCanvas(size, size);
            var rng = new System.Random(seed);
            for (var i = 0; i < count; i++)
            {
                var x = rng.Next(size);
                var y = rng.Next(size);
                var dot = rng.Next(1, maxDot + 1);
                var b = brightness * (0.5f + (float)rng.NextDouble() * 0.5f);
                var color = rng.Next(10) == 0
                    ? new Color(b, b * 0.7f, b * 0.55f)
                    : new Color(b * 0.8f, b * 0.9f, b);
                for (var dy = 0; dy < dot; dy++)
                for (var dx = 0; dx < dot; dx++)
                {
                    c.Set((x + dx) % size, (y + dy) % size, color);
                }
            }
            return c;
        }

        private static PixelCanvas Heart()
        {
            var c = new PixelCanvas(18, 16);
            var red = new Color(0.95f, 0.25f, 0.30f);
            c.FillCircle(5, 10, 4, red);
            c.FillCircle(12, 10, 4, red);
            c.FillPolygon(new List<Vector2>
            {
                new Vector2(1, 9), new Vector2(16, 9), new Vector2(8, 1)
            }, red);
            c.FillCircle(5, 11, 1, new Color(1f, 0.7f, 0.75f));
            return c;
        }

        private static PixelCanvas MissileIcon()
        {
            var c = new PixelCanvas(14, 20);
            c.FillPolygon(new List<Vector2>
            {
                new Vector2(7, 19), new Vector2(10, 12), new Vector2(10, 4), new Vector2(4, 4), new Vector2(4, 12)
            }, new Color(0.90f, 0.92f, 0.96f));
            c.FillPolygon(new List<Vector2>
            {
                new Vector2(7, 19), new Vector2(9, 14), new Vector2(5, 14)
            }, new Color(0.85f, 0.25f, 0.25f));
            c.FillPolygon(new List<Vector2>
            {
                new Vector2(4, 6), new Vector2(1, 2), new Vector2(4, 2)
            }, new Color(0.85f, 0.25f, 0.25f));
            c.FillPolygon(new List<Vector2>
            {
                new Vector2(10, 6), new Vector2(13, 2), new Vector2(10, 2)
            }, new Color(0.85f, 0.25f, 0.25f));
            return c;
        }
    }
}
