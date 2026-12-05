using UnityEngine;
using UnityEngine.UI;
using RevoBattle.Core;
using RevoBattle.Combat;
using RevoBattle.World;

namespace RevoBattle.UI
{
    /// <summary>
    /// Lightweight HUD presenter. Assign the scene references in the Inspector;
    /// it deliberately uses built-in UGUI Text/Slider to avoid an extra UI package.
    /// </summary>
    public sealed class MatchHudPresenter : MonoBehaviour
    {
        [Header("Scene references")]
        [SerializeField] private MatchFlowController matchFlow;
        [SerializeField] private MatchRoster roster;
        [SerializeField] private Health localHealth;
        [SerializeField] private WeaponController localWeapon;
        [SerializeField] private ZoneController zone;

        [Header("HUD widgets")]
        [SerializeField] private Text stateLabel;
        [SerializeField] private Text timerLabel;
        [SerializeField] private Text aliveLabel;
        [SerializeField] private Text healthLabel;
        [SerializeField] private Slider healthBar;
        [SerializeField] private Text ammoLabel;
        [SerializeField] private Text zoneLabel;
        [SerializeField] private Button startButton;

        private void OnEnable()
        {
            if (matchFlow) matchFlow.StateChanged += OnStateChanged;
            if (startButton) startButton.onClick.AddListener(BeginMatch);
            if (localHealth) localHealth.Changed += OnHealthChanged;
            if (localWeapon) localWeapon.AmmoChanged += OnAmmoChanged;
            RefreshAll();
        }

        private void OnDisable()
        {
            if (matchFlow) matchFlow.StateChanged -= OnStateChanged;
            if (startButton) startButton.onClick.RemoveListener(BeginMatch);
            if (localHealth) localHealth.Changed -= OnHealthChanged;
            if (localWeapon) localWeapon.AmmoChanged -= OnAmmoChanged;
        }

        private void Update()
        {
            if (matchFlow && timerLabel)
                timerLabel.text = FormatTime(matchFlow.RemainingSeconds);

            if (roster && aliveLabel)
                aliveLabel.text = Localized("ALIVE: ", "الأحياء: ") + roster.AliveCount;

            if (zone && zoneLabel)
                zoneLabel.text = Localized("ZONE ", "المنطقة ") +
                    Mathf.CeilToInt(zone.CurrentRadius) + " m";
        }

        private void RefreshAll()
        {
            if (matchFlow) OnStateChanged(matchFlow.State);
            if (localHealth) OnHealthChanged(localHealth.Current, localHealth.MaxHealth);
            if (localWeapon) OnAmmoChanged(localWeapon.Ammo, localWeapon.ReserveAmmo);
            if (matchFlow && timerLabel) timerLabel.text = FormatTime(matchFlow.RemainingSeconds);
            if (roster && aliveLabel)
                aliveLabel.text = Localized("ALIVE: ", "الأحياء: ") + roster.AliveCount;
            if (zone && zoneLabel)
                zoneLabel.text = Localized("ZONE ", "المنطقة ") +
                    Mathf.CeilToInt(zone.CurrentRadius) + " m";
        }

        private void BeginMatch()
        {
            if (matchFlow && matchFlow.State == MatchState.Waiting && roster && roster.HasPlayers)
                matchFlow.BeginMatch();
        }

        private void OnStateChanged(MatchState state)
        {
            if (startButton) startButton.gameObject.SetActive(state == MatchState.Waiting);
            if (!stateLabel) return;
            switch (state)
            {
                case MatchState.Waiting: stateLabel.text = Localized("WAITING", "في الانتظار"); break;
                case MatchState.Warmup: stateLabel.text = Localized("GET READY", "استعد"); break;
                case MatchState.InProgress: stateLabel.text = Localized("BATTLE IN PROGRESS", "المعركة جارية"); break;
                case MatchState.FinalDuel: stateLabel.text = Localized("FINAL DUEL", "المواجهة النهائية"); break;
                case MatchState.Finished: stateLabel.text = Localized("MATCH FINISHED", "انتهت الجولة"); break;
            }
        }

        private void OnHealthChanged(float current, float maximum)
        {
            if (healthLabel)
                healthLabel.text = Localized("HP ", "الصحة ") +
                    Mathf.CeilToInt(current) + " / " + Mathf.CeilToInt(maximum);
            if (healthBar)
            {
                healthBar.minValue = 0f;
                healthBar.maxValue = Mathf.Max(1f, maximum);
                healthBar.value = Mathf.Clamp(current, 0f, healthBar.maxValue);
            }
        }

        private void OnAmmoChanged(int magazine, int reserve)
        {
            if (ammoLabel)
                ammoLabel.text = magazine + " / " + reserve;
        }

        private string Localized(string english, string arabic)
        {
            return LocalizationService.Instance
                ? LocalizationService.Instance.Directional(english, arabic)
                : english;
        }

        private static string FormatTime(float seconds)
        {
            int total = Mathf.Max(0, Mathf.CeilToInt(seconds));
            return (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
        }
    }
}
