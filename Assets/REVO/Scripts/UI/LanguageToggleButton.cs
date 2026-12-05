using UnityEngine;

namespace RevoBattle.UI
{
    public sealed class LanguageToggleButton : MonoBehaviour
    {
        public void ToggleLanguage()
        {
            LocalizationService service = LocalizationService.Instance;
            if (!service) return;
            service.SetLanguage(service.Language == GameLanguage.Arabic
                ? GameLanguage.English : GameLanguage.Arabic);
        }
    }
}
