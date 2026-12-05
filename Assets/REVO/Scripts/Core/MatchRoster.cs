using System;
using System.Collections.Generic;
using UnityEngine;

namespace RevoBattle.Core
{
    [Serializable]
    public sealed class MatchPlayer
    {
        public string playerId;
        public string displayName;
        public bool isAlive = true;
        public int eliminations;
    }

    public sealed class MatchRoster : MonoBehaviour
    {
        [SerializeField, Range(2, 10)] private int capacity = 10;
        [SerializeField] private List<MatchPlayer> players = new List<MatchPlayer>();

        public IReadOnlyList<MatchPlayer> Players => players;
        public int AliveCount
        {
            get
            {
                int count = 0;
                foreach (MatchPlayer player in players)
                    if (player != null && player.isAlive) count++;
                return count;
            }
        }

        private void Awake()
        {
            capacity = Mathf.Clamp(capacity, 2, 10);
            if (players == null) players = new List<MatchPlayer>();
            players.RemoveAll(player => player == null || string.IsNullOrWhiteSpace(player.playerId));
        }

        public bool AddPlayer(string id, string name)
        {
            if (players == null) players = new List<MatchPlayer>();
            id = id?.Trim();
            name = name?.Trim();

            if (string.IsNullOrEmpty(id) || players.Count >= Mathf.Clamp(capacity, 2, 10))
                return false;

            if (players.Exists(player => player != null &&
                string.Equals(player.playerId, id, StringComparison.Ordinal)))
                return false;

            players.Add(new MatchPlayer
            {
                playerId = id,
                displayName = string.IsNullOrEmpty(name) ? "Player" : name,
                isAlive = true,
                eliminations = 0
            });
            return true;
        }

        public bool Eliminate(string id, string killerId = null)
        {
            if (players == null || string.IsNullOrWhiteSpace(id)) return false;

            MatchPlayer victim = players.Find(player => player != null &&
                string.Equals(player.playerId, id, StringComparison.Ordinal));
            if (victim == null || !victim.isAlive) return false;

            victim.isAlive = false;

            if (!string.IsNullOrWhiteSpace(killerId) &&
                !string.Equals(killerId, id, StringComparison.Ordinal))
            {
                MatchPlayer killer = players.Find(player => player != null &&
                    string.Equals(player.playerId, killerId, StringComparison.Ordinal));
                if (killer != null && killer.isAlive)
                    killer.eliminations++;
            }

            return true;
        }
    }
}
