using UnityEngine;

namespace SlopShotVR
{
    /// <summary>
    /// Generates short procedural sound effects at runtime (no audio assets).
    /// Shot: a quick noise burst with a decaying low-pass feel.
    /// Hit: a bright two-tone ding.
    /// </summary>
    public static class ProceduralAudio
    {
        static AudioClip m_ShotClip;
        static AudioClip m_HitClip;

        public static AudioClip ShotClip
        {
            get
            {
                if (m_ShotClip == null)
                    m_ShotClip = CreateShotClip();
                return m_ShotClip;
            }
        }

        public static AudioClip HitClip
        {
            get
            {
                if (m_HitClip == null)
                    m_HitClip = CreateHitClip();
                return m_HitClip;
            }
        }

        static AudioClip CreateShotClip()
        {
            const int sampleRate = 22050;
            const float duration = 0.12f;
            int count = Mathf.RoundToInt(sampleRate * duration);
            float[] data = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / sampleRate;
                float envelope = Mathf.Exp(-t * 45f);
                // Noise burst plus a low thump.
                float noise = Random.Range(-1f, 1f) * 0.6f;
                float thump = Mathf.Sin(2f * Mathf.PI * 110f * t) * 0.5f;
                data[i] = (noise + thump) * envelope;
            }
            return MakeClip("Shot", data, sampleRate);
        }

        static AudioClip CreateHitClip()
        {
            const int sampleRate = 22050;
            const float duration = 0.25f;
            int count = Mathf.RoundToInt(sampleRate * duration);
            float[] data = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / sampleRate;
                float envelope = Mathf.Exp(-t * 12f);
                float tone = Mathf.Sin(2f * Mathf.PI * 880f * t) * 0.5f
                           + Mathf.Sin(2f * Mathf.PI * 1320f * t) * 0.3f;
                data[i] = tone * envelope;
            }
            return MakeClip("Hit", data, sampleRate);
        }

        static AudioClip MakeClip(string name, float[] data, int sampleRate)
        {
            AudioClip clip = AudioClip.Create(name, data.Length, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
