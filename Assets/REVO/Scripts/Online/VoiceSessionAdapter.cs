using System;
using UnityEngine;
namespace RevoBattle.Online
{
    // Implement this interface using the Photon Voice SDK after SDK installation and App ID setup.
    public abstract class VoiceSessionAdapter : MonoBehaviour
    {
        public abstract bool IsMicrophonePermissionGranted { get; }
        public abstract void RequestMicrophonePermission(Action<bool> completed);
        public abstract void SetMicrophoneMuted(bool muted);
        public abstract void SetSpeakerMuted(bool muted);
        public abstract void SetRemotePlayerMuted(string playerId, bool muted);
    }
}
