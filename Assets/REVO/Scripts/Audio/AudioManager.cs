using UnityEngine;
using UnityEngine.SceneManagement;

namespace RevoBattle.Audio
{
    /// <summary>
    /// Runtime procedural prototype soundscape. Uses generated original clips;
    /// replace with licensed recordings before commercial release.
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
        [Range(0f, 1f)] public float ambienceVolume = 0.18f;
        [Range(0f, 1f)] public float spatialBlend = 1f;

        private AudioSource[] pool;
        private AudioSource ambienceSource;
        private int poolIndex;
        private AudioClip pistolShot, smgShot, rifleShot, shotgunShot, sniperShot;
        private AudioClip[] footsteps;
        private AudioClip reload, explosion, hit, zoneWarning, uiClick, dryFire;
        private AudioClip jump, landing, death;
        private AudioClip desertAmbience, forestAmbience, snowAmbience, quarryAmbience, harborAmbience, relayAmbience;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            if (instance) return;
            new GameObject("REVO Audio Manager").AddComponent<AudioManager>();
        }

        private void Awake()
        {
            if (instance && instance != this) { Destroy(gameObject); return; }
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
                source.maxDistance = 100f;
                source.dopplerLevel = 0f;
                pool[i] = source;
            }

            GameObject ambienceObject = new GameObject("Ambient Soundscape");
            ambienceObject.transform.SetParent(transform, false);
            ambienceSource = ambienceObject.AddComponent<AudioSource>();
            ambienceSource.playOnAwake = false;
            ambienceSource.loop = true;
            ambienceSource.spatialBlend = 0f;
            ambienceSource.priority = 180;

            pistolShot = MakeImpact("REVO_Pistol_Shot", 0.17f, 125f, 0.9f, 0.78f);
            smgShot = MakeImpact("REVO_SMG_Shot", 0.14f, 155f, 0.76f, 0.95f);
            rifleShot = MakeImpact("REVO_Rifle_Shot", 0.23f, 78f, 1.1f, 0.9f);
            shotgunShot = MakeImpact("REVO_Shotgun_Blast", 0.34f, 54f, 1.6f, 1.2f);
            sniperShot = MakeImpact("REVO_Sniper_Report", 0.42f, 42f, 1.35f, 1.1f);
            footsteps = new[]
            {
                MakeImpact("REVO_Footstep_A", 0.12f, 74f, 0.2f, 0.22f),
                MakeImpact("REVO_Footstep_B", 0.14f, 91f, 0.18f, 0.2f),
                MakeImpact("REVO_Footstep_C", 0.11f, 58f, 0.22f, 0.24f)
            };
            reload = MakeImpact("REVO_Reload_Metal", 0.32f, 720f, 0.22f, 0.3f);
            explosion = MakeImpact("REVO_Grenade_Explosion", 0.82f, 43f, 2.2f, 1.1f);
            hit = MakeImpact("REVO_Hit_Impact", 0.11f, 180f, 0.35f, 0.35f);
            zoneWarning = MakeTone("REVO_Zone_Warning", 0.52f, 660f, 0.25f);
            uiClick = MakeTone("REVO_UI_Click", 0.055f, 980f, 0.16f);
            dryFire = MakeImpact("REVO_Dry_Fire", 0.075f, 420f, 0.12f, 0.1f);
            jump = MakeImpact("REVO_Player_Jump", 0.16f, 190f, 0.28f, 0.16f);
            landing = MakeImpact("REVO_Player_Landing", 0.2f, 68f, 0.52f, 0.2f);
            death = MakeImpact("REVO_Player_Eliminated", 0.48f, 58f, 0.72f, 0.42f);

            desertAmbience = MakeAmbience("REVO_Ambience_Desert", 0);
            forestAmbience = MakeAmbience("REVO_Ambience_Forest", 1);
            snowAmbience = MakeAmbience("REVO_Ambience_Snow", 2);
            quarryAmbience = MakeAmbience("REVO_Ambience_Quarry", 3);
            harborAmbience = MakeAmbience("REVO_Ambience_Harbor", 4);
            relayAmbience = MakeAmbience("REVO_Ambience_Relay", 5);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void Start() => SetSceneAmbience(SceneManager.GetActiveScene().name);

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            if (instance == this) instance = null;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => SetSceneAmbience(scene.name);

        private void SetSceneAmbience(string sceneName)
        {
            if (!ambienceSource) return;
            AudioClip clip = desertAmbience;
            if (sceneName.Contains("Forest")) clip = forestAmbience;
            else if (sceneName.Contains("Snow")) clip = snowAmbience;
            else if (sceneName.Contains("Quarry")) clip = quarryAmbience;
            else if (sceneName.Contains("Harbor")) clip = harborAmbience;
            else if (sceneName.Contains("Relay")) clip = relayAmbience;

            if (ambienceSource.clip == clip && ambienceSource.isPlaying) return;
            ambienceSource.Stop();
            ambienceSource.clip = clip;
            ambienceSource.volume = masterVolume * ambienceVolume;
            if (clip) ambienceSource.Play();
        }

        public void PlayGunshot(Vector3 position, Combat.WeaponClass weaponClass)
        {
            AudioClip clip = pistolShot;
            switch (weaponClass)
            {
                case Combat.WeaponClass.SMG: clip = smgShot; break;
                case Combat.WeaponClass.AssaultRifle: clip = rifleShot; break;
                case Combat.WeaponClass.Shotgun: clip = shotgunShot; break;
                case Combat.WeaponClass.Sniper: clip = sniperShot; break;
                case Combat.WeaponClass.Grenade: clip = explosion; break;
            }
            float pitch = Random.Range(0.96f, 1.04f);
            PlayAt(clip, position, 1f, pitch, effectsVolume);
        }

        public void PlayFootstep(Vector3 position, bool sprinting, bool crouching)
        {
            AudioClip clip = footsteps[Random.Range(0, footsteps.Length)];
            float volume = crouching ? 0.2f : (sprinting ? 0.68f : 0.46f);
            float pitch = crouching ? 0.8f : (sprinting ? 1.18f : 1f);
            PlayAt(clip, position, volume, pitch, effectsVolume);
        }

        public void PlayReload(Vector3 position) =>
            PlayAt(reload, position, 0.72f, Random.Range(0.92f, 1.08f), effectsVolume);
        public void PlayExplosion(Vector3 position) =>
            PlayAt(explosion, position, 1f, Random.Range(0.94f, 1.06f), effectsVolume);
        public void PlayHit(Vector3 position) =>
            PlayAt(hit, position, 0.75f, Random.Range(0.9f, 1.1f), effectsVolume);
        public void PlayZoneWarning(Vector3 position) =>
            PlayAt(zoneWarning, position, 0.9f, 1f, effectsVolume);
        public void PlayUiClick() => PlayAt(uiClick, Vector3.zero, 1f, 1f, uiVolume, true);
        public void PlayDryFire(Vector3 position) => PlayAt(dryFire, position, 0.8f, 1f, effectsVolume);
        public void PlayJump(Vector3 position) =>
            PlayAt(jump, position, 0.62f, Random.Range(0.96f, 1.04f), effectsVolume);
        public void PlayLanding(Vector3 position, float impact = 1f) =>
            PlayAt(landing, position, Mathf.Clamp(impact, 0.25f, 1.35f), Random.Range(0.94f, 1.06f), effectsVolume);
        public void PlayElimination(Vector3 position) =>
            PlayAt(death, position, 0.9f, Random.Range(0.96f, 1.04f), effectsVolume);

        public void SetMasterVolume(float value)
        {
            masterVolume = Mathf.Clamp01(value);
            if (ambienceSource) ambienceSource.volume = masterVolume * ambienceVolume;
        }

        public void SetAmbienceVolume(float value)
        {
            ambienceVolume = Mathf.Clamp01(value);
            if (ambienceSource) ambienceSource.volume = masterVolume * ambienceVolume;
        }

        private void PlayAt(AudioClip clip, Vector3 position, float volume, float pitch,
            float categoryVolume, bool isUi = false)
        {
            if (!clip || masterVolume <= 0f || categoryVolume <= 0f || pool == null) return;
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

        private static AudioClip MakeImpact(string clipName, float seconds, float baseFrequency,
            float strength, float noiseAmount)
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
                float crack = noise * noiseAmount * (t < 0.18f ? 0.72f : 0.18f);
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
                samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * vibrato * t) * envelope * strength;
            }
            return CreateClip(clipName, samples);
        }

        private static AudioClip MakeAmbience(string clipName, int style)
        {
            const float seconds = 6f;
            int count = Mathf.CeilToInt(seconds * SampleRate);
            float[] samples = new float[count];
            float phaseA = 0f, phaseB = 0f;
            float baseA = style == 3 ? 54f : (style == 5 ? 92f : 38f);
            float baseB = style == 1 ? 720f : (style == 4 ? 180f : 125f);
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)count;
                float slow = 0.65f + 0.35f * Mathf.Sin(2f * Mathf.PI * (0.12f + style * 0.012f) * t * seconds);
                float noise = Random.Range(-1f, 1f);
                phaseA += 2f * Mathf.PI * baseA / SampleRate;
                phaseB += 2f * Mathf.PI * baseB / SampleRate;
                float low = Mathf.Sin(phaseA) * 0.22f;
                float high = Mathf.Sin(phaseB) * (style == 1 ? 0.07f : 0.035f);
                float texture = noise * (style == 4 ? 0.09f : 0.055f);
                if (style == 1)
                {
                    float bird = Mathf.Sin(2f * Mathf.PI * (1700f + 380f * Mathf.Sin(t * 90f)) * t);
                    texture += bird * (Mathf.Sin(t * 31f) > 0.91f ? 0.12f : 0f);
                }
                if (style == 4) texture += Mathf.Sin(2f * Mathf.PI * 0.7f * t * seconds) * 0.035f;
                samples[i] = Mathf.Clamp((low + high + texture) * slow, -0.25f, 0.25f);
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
