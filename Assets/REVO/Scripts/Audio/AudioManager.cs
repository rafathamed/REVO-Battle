using UnityEngine;

namespace RevoBattle.Audio
{
    /// <summary>
    /// Lightweight original procedural SFX. Clips are synthesized at runtime,
    /// so the project does not depend on unlicensed third-party audio assets.
    /// Attachments and gameplay events can call these public methods directly.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AudioManager : MonoBehaviour
    {
        private const int SampleRate = 22050;
        private const int PoolSize = 18;
        private static AudioManager instance;
        public static AudioManager Instance => instance;

        [Range(0f, 1f)] public float masterVolume = 1f;
        [Range(0f, 1f)] public float effectsVolume = 0.85f;
        [Range(0f, 1f)] public float uiVolume = 0.8f;
        [Range(0f, 1f)] public float spatialBlend = 1f;

        private AudioSource[] pool;
        private int poolIndex;
        private AudioClip gunshot;
        private AudioClip rifleShot;
        private AudioClip footstep;
        private AudioClip reload;
        private AudioClip explosion;
        private AudioClip hit;
        private AudioClip zoneWarning;
        private AudioClip uiClick;
        private AudioClip dryFire;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            if (instance) return;
            GameObject root = new GameObject("REVO Audio Manager");
            root.AddComponent<AudioManager>();
        }

        private void Awake()
        {
            if (instance && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
            pool = new AudioSource[PoolSize];
            for (int i = 0; i < pool.Length; i++)
            {
                GameObject emitter = new GameObject("SFX Emitter " + i.ToString("00"));
                emitter.transform.SetParent(transform, false);
                AudioSource source = emitter.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.spatialBlend = spatialBlend;
                source.rolloffMode = AudioRolloffMode.Logarithmic;
                source.minDistance = 2.5f;
                source.maxDistance = 85f;
                source.dopplerLevel = 0f;
                pool[i] = source;
            }

            gunshot = MakeImpact("REVO_Pistol_Shot", 0.19f, 105f, 0.95f);
            rifleShot = MakeImpact("REVO_Rifle_Shot", 0.24f, 72f, 1.25f);
            footstep = MakeImpact("REVO_Footstep", 0.13f, 68f, 0.24f);
            reload = MakeImpact("REVO_Reload_Metal", 0.32f, 720f, 0.22f);
            explosion = MakeImpact("REVO_Grenade_Explosion", 0.72f, 48f, 2.2f);
            hit = MakeImpact("REVO_Hit_Impact", 0.11f, 180f, 0.35f);
            zoneWarning = MakeTone("REVO_Zone_Warning", 0.42f, 660f, 0.28f);
            uiClick = MakeTone("REVO_UI_Click", 0.055f, 980f, 0.16f);
            dryFire = MakeImpact("REVO_Dry_Fire", 0.075f, 420f, 0.12f);
        }

        private void OnDestroy()
        {
            if (instance == this) instance = null;
        }

        public void PlayGunshot(Vector3 position, Combat.WeaponClass weaponClass)
        {
            AudioClip clip = weaponClass == Combat.WeaponClass.Pistol ||
                             weaponClass == Combat.WeaponClass.SMG ? gunshot : rifleShot;
            float pitch = weaponClass == Combat.WeaponClass.Sniper ? 0.78f :
                          weaponClass == Combat.WeaponClass.Shotgun ? 0.9f :
                          Random.Range(0.96f, 1.04f);
            PlayAt(clip, position, 1f, pitch, effectsVolume);
        }

        public void PlayFootstep(Vector3 position, bool sprinting, bool crouching)
        {
            float volume = crouching ? 0.22f : (sprinting ? 0.7f : 0.48f);
            float pitch = crouching ? 0.78f : (sprinting ? 1.22f : 1f);
            PlayAt(footstep, position, volume, pitch, effectsVolume);
        }

        public void PlayReload(Vector3 position)
        {
            PlayAt(reload, position, 0.72f, Random.Range(0.92f, 1.08f), effectsVolume);
        }

        public void PlayExplosion(Vector3 position)
        {
            PlayAt(explosion, position, 1f, Random.Range(0.94f, 1.06f), effectsVolume);
        }

        public void PlayHit(Vector3 position)
        {
            PlayAt(hit, position, 0.75f, Random.Range(0.9f, 1.1f), effectsVolume);
        }

        public void PlayZoneWarning(Vector3 position)
        {
            PlayAt(zoneWarning, position, 0.9f, 1f, effectsVolume);
        }

        public void PlayUiClick()
        {
            PlayAt(uiClick, Vector3.zero, 1f, 1f, uiVolume, true);
        }

        public void PlayDryFire(Vector3 position)
        {
            PlayAt(dryFire, position, 0.8f, 1f, effectsVolume);
        }

        private void PlayAt(AudioClip clip, Vector3 position, float volume, float pitch,
            float categoryVolume, bool isUi = false)
        {
            if (!clip || masterVolume <= 0f || categoryVolume <= 0f) return;
            AudioSource source = GetSource();
            source.transform.position = position;
            source.spatialBlend = isUi ? 0f : spatialBlend;
            source.pitch = pitch;
            source.volume = Mathf.Clamp01(masterVolume * categoryVolume * volume);
            source.clip = clip;
            source.loop = false;
            source.Play();
        }

        private AudioSource GetSource()
        {
            for (int i = 0; i < pool.Length; i++)
            {
                AudioSource candidate = pool[poolIndex];
                poolIndex = (poolIndex + 1) % pool.Length;
                if (!candidate.isPlaying) return candidate;
            }

            AudioSource fallback = pool[poolIndex];
            poolIndex = (poolIndex + 1) % pool.Length;
            fallback.Stop();
            return fallback;
        }

        private static AudioClip MakeImpact(string clipName, float seconds, float baseFrequency, float strength)
        {
            int count = Mathf.CeilToInt(seconds * SampleRate);
            float[] samples = new float[count];
            float phase = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)count;
                float envelope = Mathf.Pow(1f - t, 3.2f);
                float noise = Random.Range(-1f, 1f);
                phase += 2f * Mathf.PI * baseFrequency * (1f - 0.42f * t) / SampleRate;
                float low = Mathf.Sin(phase);
                float crack = noise * (t < 0.18f ? 0.72f : 0.18f);
                samples[i] = Mathf.Clamp((low * 0.65f + crack) * envelope * strength, -1f, 1f);
            }
            return CreateClip(clipName, samples);
        }

        private static AudioClip MakeTone(string clipName, float seconds, float frequency, float strength)
        {
            int count = Mathf.CeilToInt(seconds * SampleRate);
            float[] samples = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)count;
                float envelope = Mathf.Sin(Mathf.PI * t);
                float vibrato = 1f + 0.018f * Mathf.Sin(t * 42f);
                float wave = Mathf.Sin(2f * Mathf.PI * frequency * vibrato * t);
                samples[i] = wave * envelope * strength;
            }
            return CreateClip(clipName, samples);
        }

        private static AudioClip CreateClip(string clipName, float[] samples)
        {
            AudioClip clip = AudioClip.Create(clipName, samples.Length, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
