using System;
using UnityEngine;
using UnityEngine.UI;

namespace RevoBattle.Online
{
    /// <summary>
    /// UI-facing lobby coordinator. A concrete NetworkSessionAdapter and VoiceSessionAdapter
    /// must be supplied by the selected online SDK before public matchmaking can work.
    /// </summary>
    public sealed class RoomLobbyController : MonoBehaviour
    {
        [SerializeField] private NetworkSessionAdapter network;
        [SerializeField] private VoiceSessionAdapter voice;
        [SerializeField] private InputField roomCodeInput;
        [SerializeField] private Text statusLabel;
        [SerializeField] private Text generatedCodeLabel;
        [SerializeField, Range(2, 10)] private int maxPlayers = 10;

        public event Action<string> RoomCodeGenerated;

        private void Awake()
        {
            if (!network) network = GetComponent<NetworkSessionAdapter>();
            if (!voice) voice = GetComponent<VoiceSessionAdapter>();
        }

        private void OnEnable()
        {
            if (network != null) network.StatusMessage += OnNetworkStatus;
        }

        private void OnDisable()
        {
            if (network != null) network.StatusMessage -= OnNetworkStatus;
        }

        public void CreatePrivateRoom()
        {
            if (!RequireNetwork()) return;
            string code = RoomCodeRules.Generate();
            if (roomCodeInput) roomCodeInput.text = code;
            if (generatedCodeLabel) generatedCodeLabel.text = code;
            RoomCodeGenerated?.Invoke(code);
            network.CreateRoom(code, Mathf.Clamp(maxPlayers, 2, 10));
        }

        public void JoinPrivateRoom()
        {
            if (!RequireNetwork()) return;
            string code = roomCodeInput ? roomCodeInput.text.Trim().ToUpperInvariant() : string.Empty;
            if (!RoomCodeRules.IsValid(code))
            {
                SetStatus("Invalid room code / رمز الغرفة غير صالح");
                return;
            }
            network.JoinRoom(code);
        }

        public void LeaveRoom()
        {
            if (!RequireNetwork()) return;
            network.LeaveRoom();
        }

        public void SetMicrophoneEnabled(bool enabled)
        {
            if (!voice)
            {
                SetStatus("Voice adapter is not configured / نظام الصوت غير مربوط");
                return;
            }

            if (!enabled)
            {
                voice.SetMicrophoneMuted(true);
                if (network) network.SetLocalVoiceEnabled(false);
                return;
            }

            if (voice.IsMicrophonePermissionGranted)
            {
                voice.SetMicrophoneMuted(false);
                if (network) network.SetLocalVoiceEnabled(true);
                return;
            }

            voice.RequestMicrophonePermission(granted =>
            {
                if (!this || !isActiveAndEnabled) return;
                voice.SetMicrophoneMuted(!granted);
                if (network) network.SetLocalVoiceEnabled(granted);
                if (!granted) SetStatus("Microphone permission denied / تم رفض إذن الميكروفون");
            });
        }

        public void SetSpeakerEnabled(bool enabled)
        {
            if (!voice)
            {
                SetStatus("Voice adapter is not configured / نظام الصوت غير مربوط");
                return;
            }
            voice.SetSpeakerMuted(!enabled);
        }

        public void SetRemotePlayerMuted(string playerId, bool muted)
        {
            if (string.IsNullOrWhiteSpace(playerId) || !voice) return;
            voice.SetRemotePlayerMuted(playerId, muted);
            if (network) network.SetPlayerVoiceEnabled(playerId, !muted);
        }

        private bool RequireNetwork()
        {
            if (network) return true;
            SetStatus("Online SDK adapter is not installed / لم يتم ربط مزود اللعب الجماعي");
            return false;
        }

        private void OnNetworkStatus(string message) => SetStatus(message);

        private void SetStatus(string message)
        {
            if (statusLabel) statusLabel.text = message ?? string.Empty;
        }
    }
}
