using UnityEngine;
namespace RevoBattle.Core
{
    public enum GraphicsPreset { Low, Medium, High, Ultra }
    public sealed class GameSettings : MonoBehaviour
    {
        public static GameSettings Instance { get; private set; }
        public GraphicsPreset Graphics { get; private set; } = GraphicsPreset.Medium;
        public float CameraSensitivity { get; private set; } = 2f;
        public float MasterVolume { get; private set; } = 1f;
        private void Awake()
        {
            if (Instance && Instance != this) { Destroy(gameObject); return; }
            Instance = this; DontDestroyOnLoad(gameObject);
            Graphics = (GraphicsPreset)PlayerPrefs.GetInt("revo.graphics", (int)GraphicsPreset.Medium);
            CameraSensitivity = PlayerPrefs.GetFloat("revo.sensitivity", 2f);
            MasterVolume = PlayerPrefs.GetFloat("revo.volume", 1f);
            ApplyGraphics();
        }
        public void SetGraphics(GraphicsPreset preset) { Graphics = preset; PlayerPrefs.SetInt("revo.graphics", (int)preset); ApplyGraphics(); Save(); }
        public void SetSensitivity(float value) { CameraSensitivity = Mathf.Clamp(value, 0.1f, 10f); PlayerPrefs.SetFloat("revo.sensitivity", CameraSensitivity); Save(); }
        public void SetMasterVolume(float value) { MasterVolume = Mathf.Clamp01(value); AudioListener.volume = MasterVolume; PlayerPrefs.SetFloat("revo.volume", MasterVolume); Save(); }
        private void ApplyGraphics()
        {
            int level = Graphics == GraphicsPreset.Low ? 0 : Graphics == GraphicsPreset.Medium ? 1 : Graphics == GraphicsPreset.High ? 2 : 3;
            QualitySettings.SetQualityLevel(Mathf.Clamp(level, 0, QualitySettings.names.Length - 1), true);
        }
        private static void Save() { PlayerPrefs.Save(); }
    }
}
