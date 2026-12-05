using System;
using UnityEngine;

namespace RevoBattle.Online
{
    public enum SessionStatus { Offline, Connecting, InRoom, Failed }
    public abstract class NetworkSessionAdapter : MonoBehaviour
    {
        public abstract SessionStatus Status { get; }
        public abstract event Action<string> StatusMessage;
        public abstract void CreateRoom(string roomCode, int maxPlayers);
        public abstract void JoinRoom(string roomCode);
        public abstract void LeaveRoom();
        public abstract void SetLocalVoiceEnabled(bool enabled);
        public abstract void SetPlayerVoiceEnabled(string playerId, bool enabled);
    }
}
