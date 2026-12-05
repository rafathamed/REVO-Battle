using System;
using UnityEngine;

namespace RevoBattle.UI
{
    public enum GameLanguage { English, Arabic }
    public sealed class LocalizationService : MonoBehaviour
    {
        public static LocalizationService Instance { get; private set; }
        [SerializeField] private GameLanguage language = GameLanguage.English;
        public GameLanguage Language => language;
        public event Action<GameLanguage> LanguageChanged;
        private void Awake()
        {
            if (Instance && Instance != this) { Destroy(gameObject); return; }
            Instance = this; DontDestroyOnLoad(gameObject);
            language = (GameLanguage)PlayerPrefs.GetInt("revo.language", 0);
        }
        public void SetLanguage(GameLanguage value)
        {
            language = value; PlayerPrefs.SetInt("revo.language", (int)value);
            PlayerPrefs.Save(); LanguageChanged?.Invoke(language);
        }
        public string Directional(string english, string arabic) => language == GameLanguage.Arabic ? arabic : english;
    }
}
