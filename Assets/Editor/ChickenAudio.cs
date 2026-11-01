using System;
using System.Collections.Generic;
using System.IO;
namespace ChickenStorm.EditorTools { using UnityEditor; using UnityEngine;

    /// <summary>
    /// All audio is synthesized here into 16-bit mono WAV files under
    /// Assets/Audio, so the project carries no external sound assets.
    /// Effects are short chiptune-style blips; each stage gets its own
    /// eight-second music loop.
    /// </summary>
    public static class ChickenAudio
    {
        public const string AudioRoot = "Assets/Audio";
        private const int Rate = 22050;

        public static AudioClip Load(string folder, string name) =>
            AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioRoot}/{folder}/{name}.wav");

        public static void BuildAll()
        {
            Sfx("shoot", Shoot(0.09f, 900f, 320f, 0.55f));
            Sfx("shoot_spread", Shoot(0.12f, 800f, 260f, 0.8f));
            Sfx("egg_pop", Tone(0.06f, 1400f, 900f, WaveKind.Square, 0.4f));
            Sfx("chicken_die", ChickenDie());
            Sfx("ship_hit", NoiseHit(0.22f, 0.9f, 120f));
            Sfx("explosion", NoiseHit(0.55f, 1f, 55f));
            Sfx("missile", Missile());
            Sfx("powerup", Arpeggio(new[] { 523f, 659f, 784f, 1046f }, 0.07f));
            Sfx("pickup_food", Arpeggio(new[] { 660f, 880f }, 0.06f));
            Sfx("pickup_missile", Arpeggio(new[] { 440f, 660f, 880f }, 0.08f));
            Sfx("egg_lay", Tone(0.12f, 500f, 350f, WaveKind.Sine, 0.35f));
            Sfx("dive", Tone(0.35f, 1500f, 400f, WaveKind.Saw, 0.3f));
            Sfx("boss_barrage", Tone(0.3f, 180f, 90f, WaveKind.Square, 0.6f));
            Sfx("boss_phase", Arpeggio(new[] { 220f, 233f, 294f, 440f }, 0.12f));
            Sfx("boss_die", BossDie());
            Sfx("summon", Arpeggio(new[] { 980f, 1240f, 980f }, 0.05f));
            Sfx("asteroid_die", NoiseHit(0.3f, 0.8f, 70f));
            Sfx("ui_click", Tone(0.05f, 700f, 500f, WaveKind.Square, 0.3f));

            Music("menu", MenuMusic());
            Music("stage1", StageMusic(152, new[] { 57, 64, 69, 64, 55, 62, 67, 62 }, new[] { 33, 40 }));
            Music("stage2", StageMusic(176, new[] { 55, 62, 67, 62, 53, 60, 65, 60 }, new[] { 31, 38 }));
            Music("stage3", StageMusic(200, new[] { 53, 60, 65, 60, 51, 58, 63, 58 }, new[] { 29, 36 }));
        }

        // ------------------------------------------------------------------ voices

        private enum WaveKind { Square, Sine, Saw, Noise }

        private static float[] Tone(float seconds, float from, float to, WaveKind kind, float level)
        {
            var n = (int)(Rate * seconds);
            var samples = new float[n];
            double phase = 0;

            for (var i = 0; i < n; i++)
            {
                var t = (float)i / n;
                var f = Mathf.Lerp(from, to, t);
                phase += f / Rate;
                var raw = Wave(phase, kind);
                samples[i] = raw * level * Envelope(t, 0.01f);
            }

            return samples;
        }

        private static float[] Shoot(float seconds, float from, float to, float level)
        {
            var s = Tone(seconds, from, to, WaveKind.Square, level);
            var n = Tone(seconds * 0.6f, from * 1.5f, to, WaveKind.Sine, level * 0.4f);
            var mix = new float[s.Length];
            for (var i = 0; i < s.Length; i++)
            {
                mix[i] = s[i] + (i < n.Length ? n[i] : 0f);
            }
            return mix;
        }

        private static float[] ChickenDie()
        {
            var a = Tone(0.1f, 1200f, 700f, WaveKind.Saw, 0.35f);
            var b = Tone(0.14f, 700f, 300f, WaveKind.Saw, 0.3f);
            return Concat(a, b);
        }

        private static float[] BossDie()
        {
            var parts = new List<float[]>();
            for (var i = 0; i < 6; i++)
            {
                parts.Add(Tone(0.16f, 600f - i * 70f, 300f - i * 40f, WaveKind.Square, 0.4f));
            }

            parts.Add(NoiseHit(0.5f, 1f, 45f));
            return Concat(parts.ToArray());
        }

        private static float[] Missile()
        {
            var n = (int)(Rate * 0.5f);
            var samples = new float[n];
            var rng = new System.Random(7);

            for (var i = 0; i < n; i++)
            {
                var t = (float)i / n;
                var sweep = Mathf.Lerp(0.15f, 1f, t);
                var noise = (float)(rng.NextDouble() * 2 - 1);
                samples[i] = noise * sweep * 0.5f * Envelope(t, 0.05f);
            }

            return samples;
        }

        private static float[] NoiseHit(float seconds, float level, float lowpass)
        {
            var n = (int)(Rate * seconds);
            var samples = new float[n];
            var rng = new System.Random(13);
            var smooth = 0f;

            for (var i = 0; i < n; i++)
            {
                var t = (float)i / n;
                var alpha = lowpass / Rate * 6f;
                smooth += ((float)(rng.NextDouble() * 2 - 1) - smooth) * Mathf.Clamp01(alpha);
                samples[i] = smooth * level * Envelope(t, 0.005f);
            }

            return samples;
        }

        private static float[] Arpeggio(float[] notes, float per)
        {
            var parts = new List<float[]>();
            foreach (var note in notes)
            {
                parts.Add(Tone(per, note, note, WaveKind.Square, 0.4f));
            }

            return Concat(parts.ToArray());
        }

        private static float[] MenuMusic()
        {
            var melody = new[] { 72, 76, 79, 76, 74, 77, 81, 77 };
            return StageMusic(132, melody, new[] { 48, 55 });
        }

        private static float[] StageMusic(int bpm, int[] melody, int[] bassPair)
        {
            var beat = 60f / bpm;
            var total = beat * melody.Length * 2;
            var n = (int)(Rate * total);
            var samples = new float[n];
            var hatRng = new System.Random(4);

            for (var i = 0; i < n; i++)
            {
                var t = (float)i / Rate;
                var step = (int)(t / (beat * 0.5f)) % melody.Length;
                var note = melody[step];
                var inStep = t / (beat * 0.5f) - (int)(t / (beat * 0.5f));

                var freq = 440f * Mathf.Pow(2f, (note - 69) / 12f);
                var lead = WaveSimple(t * freq, WaveKind.Square) * 0.16f * Decay(inStep, 0.9f);

                var bassNote = ((int)(t / beat) % 2 == 0) ? bassPair[0] : bassPair[1];
                var bassFreq = 440f * Mathf.Pow(2f, (bassNote - 69) / 12f);
                var bass = WaveSimple(t * bassFreq, WaveKind.Saw) * 0.12f * Decay(inStep * 0.5f, 0.8f);

                var hat = ((int)(t / (beat * 0.25f)) % 2 == 1)
                    ? (float)(hatRng.NextDouble() * 2 - 1) * 0.03f
                    : 0f;

                samples[i] = lead + bass + hat;
            }

            return samples;
        }

        private static float Decay(float phase, float keep) =>
            phase < 0.02f ? 1f : Mathf.Pow(keep, (phase - 0.02f) * 14f);

        private static float Envelope(float t, float attack) =>
            t < attack ? t / attack : Mathf.Clamp01(1f - (t - attack) / (1f - attack) * 1.4f);

        private static float Wave(double phase, WaveKind kind) => WaveSimple((float)phase, kind);

        private static float WaveSimple(float phase, WaveKind kind)
        {
            var p = phase - (float)Math.Floor(phase);
            switch (kind)
            {
                case WaveKind.Square: return p < 0.5f ? 1f : -1f;
                case WaveKind.Saw: return 2f * p - 1f;
                case WaveKind.Noise: return UnityEngine.Random.value * 2f - 1f;
                default: return Mathf.Sin(p * Mathf.PI * 2f);
            }
        }

        private static float[] Concat(params float[][] parts)
        {
            var total = 0;
            foreach (var p in parts) total += p.Length;
            var all = new float[total];
            var at = 0;
            foreach (var p in parts)
            {
                Array.Copy(p, 0, all, at, p.Length);
                at += p.Length;
            }
            return all;
        }

        // ------------------------------------------------------------------ output

        private static void Sfx(string name, float[] samples) => Write("Sfx", name, samples);
        private static void Music(string name, float[] samples) => Write("Music", name, samples);

        private static void Write(string folder, string name, float[] samples)
        {
            var dir = $"{AudioRoot}/{folder}";
            PixelArt.EnsureFolder(dir);
            var path = $"{dir}/{name}.wav";

            using (var file = new FileStream(path, FileMode.Create))
            using (var writer = new BinaryWriter(file))
            {
                writer.Write(new[] { 'R', 'I', 'F', 'F' });
                writer.Write(36 + samples.Length * 2);
                writer.Write(new[] { 'W', 'A', 'V', 'E' });
                writer.Write(new[] { 'f', 'm', 't', ' ' });
                writer.Write(16);
                writer.Write((short)1);
                writer.Write((short)1);
                writer.Write(Rate);
                writer.Write(Rate * 2);
                writer.Write((short)2);
                writer.Write((short)16);
                writer.Write(new[] { 'd', 'a', 't', 'a' });
                writer.Write(samples.Length * 2);

                foreach (var s in samples)
                {
                    writer.Write((short)(Mathf.Clamp(s, -1f, 1f) * short.MaxValue));
                }
            }

            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var importer = AssetImporter.GetAtPath(path) as AudioImporter;
            if (importer != null)
            {
                importer.forceToMono = true;
                importer.SaveAndReimport();
            }
        }
    }
}
