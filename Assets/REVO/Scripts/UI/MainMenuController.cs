using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using RevoBattle.Core;

namespace RevoBattle.UI
{
    public sealed class MainMenuController : MonoBehaviour
    {
        [SerializeField] private Text statusLabel;

        public void StartPractice()
        {
            SceneManager.LoadScene("Arena_Desert");
        }

        public void ShowOnlineUnavailable()
        {
            SetStatus(LocalizationService.Instance
                ? LocalizationService.Instance.Directional(
                    "Online multiplayer requires the Photon SDK and project App ID.",
                    "اللعب الجماعي يحتاج تثبيت Photon وإضافة App ID الخاص بالمشروع.")
                : "Online multiplayer is not configured.");
        }

        public void ToggleLanguage()
        {
            LocalizationService service = LocalizationService.Instance;
            if (service)
                service.SetLanguage(service.Language == GameLanguage.Arabic
                    ? GameLanguage.English : GameLanguage.Arabic);
        }

        public void SetGraphicsLow() => SetGraphics(GraphicsPreset.Low);
        public void SetGraphicsMedium() => SetGraphics(GraphicsPreset.Medium);
        public void SetGraphicsHigh() => SetGraphics(GraphicsPreset.High);

        public void SetMasterVolume(float value)
        {
            if (GameSettings.Instance) GameSettings.Instance.SetMasterVolume(value);
        }

        public void SetCameraSensitivity(float value)
        {
            if (GameSettings.Instance) GameSettings.Instance.SetSensitivity(value);
        }

        public void QuitGame()
        {
            Application.Quit();
        }

        private void SetGraphics(GraphicsPreset preset)
        {
            if (GameSettings.Instance) GameSettings.Instance.SetGraphics(preset);
        }

        private void SetStatus(string message)
        {
            if (statusLabel) statusLabel.text = message;
        }
    }
}
