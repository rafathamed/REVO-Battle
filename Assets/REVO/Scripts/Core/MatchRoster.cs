using System;
using System.Collections.Generic;
using UnityEngine;
namespace RevoBattle.Core
{
    [Serializable] public sealed class MatchPlayer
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
        public int AliveCount { get { int count = 0; foreach (var p in players) if (p != null && p.isAlive) count++; return count; } }
        public bool AddPlayer(string id, string name)
        {
            if (players.Count >= capacity || string.IsNullOrWhiteSpace(id) || players.Exists(p => p.playerId == id)) return false;
            players.Add(new MatchPlayer { playerId = id, displayName = name, isAlive = true });
            return true;
        }
        public bool Eliminate(string id, string killerId = null)
        {
            MatchPlayer victim = players.Find(p => p.playerId == id);
            if (victim == null || !victim.isAlive) return false;
            victim.isAlive = false;
            if (!string.IsNullOrEmpty(killerId))
            {
                MatchPlayer killer = players.Find(p => p.playerId == killerId);
                if (killer != null && killer.isAlive) killer.eliminations++;
            }
            return true;
        }
    }
}
