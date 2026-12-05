using UnityEngine;
using UnityEngine.UI;

namespace RevoBattle.UI
{
    [RequireComponent(typeof(Text))]
    public sealed class LocalizedLabel : MonoBehaviour
    {
        [SerializeField] private Text target;
        [SerializeField] private string english;
        [SerializeField] private string arabic;

        private void Awake()
        {
            if (!target) target = GetComponent<Text>();
        }

        private void OnEnable()
        {
            if (LocalizationService.Instance)
                LocalizationService.Instance.LanguageChanged += Refresh;
            Refresh(LocalizationService.Instance ? LocalizationService.Instance.Language : GameLanguage.English);
        }

        private void Start()\n        {\n            Refresh(LocalizationService.Instance ? LocalizationService.Instance.Language : GameLanguage.English);\n        }\n\n        private void OnDisable()
        {
            if (LocalizationService.Instance)
                LocalizationService.Instance.LanguageChanged -= Refresh;
        }

        public void SetContent(string englishText, string arabicText)
        {
            english = englishText ?? string.Empty;
            arabic = arabicText ?? string.Empty;
            Refresh(LocalizationService.Instance ? LocalizationService.Instance.Language : GameLanguage.English);
        }

        private void Refresh(GameLanguage language)
        {
            if (!target) target = GetComponent<Text>();
            if (target) target.text = language == GameLanguage.Arabic ? arabic : english;
        }
    }
}
