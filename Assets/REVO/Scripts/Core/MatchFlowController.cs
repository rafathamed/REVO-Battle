using System;
using System.Collections;
using UnityEngine;

namespace RevoBattle.Core
{
    public enum MatchState { Waiting, Warmup, InProgress, FinalDuel, Finished }

    public sealed class MatchFlowController : MonoBehaviour
    {
        [SerializeField] private MatchSettings settings;
        [SerializeField] private MatchRoster roster;
        [SerializeField] private MatchState state = MatchState.Waiting;
        [SerializeField] private float remainingSeconds;

        public MatchState State => state;
        public float RemainingSeconds => Mathf.Max(0f, remainingSeconds);
        public event Action<MatchState> StateChanged;
        public event Action<string> MatchEnded;

        public void BeginMatch()
        {
            if (state != MatchState.Waiting || settings == null) return;
            remainingSeconds = Mathf.Max(1f, settings.DurationSeconds);
            SetState(MatchState.Warmup);
            StartCoroutine(RunMatch());
        }

        private void Update()
        {
            if ((state == MatchState.InProgress || state == MatchState.FinalDuel) &&
                roster != null && roster.HasPlayers)
            {
                ReportAlivePlayers(roster.AliveCount);
            }
        }

        public void ReportAlivePlayers(int alive)
        {
            if (state != MatchState.InProgress && state != MatchState.FinalDuel) return;
            if (alive <= 0)
                Finish("No survivors");
            else if (alive == 1 && roster != null && roster.PlayerCount >= 2)
                Finish("Last player standing");
        }

        private IEnumerator RunMatch()
        {
            yield return new WaitForSeconds(Mathf.Max(0f, settings.warmupSeconds));
            if (state != MatchState.Warmup) yield break;

            SetState(MatchState.InProgress);
            while (remainingSeconds > 0f && state == MatchState.InProgress)
            {
                remainingSeconds = Mathf.Max(0f, remainingSeconds - Time.deltaTime);
                yield return null;
            }

            if (state == MatchState.InProgress)
            {
                if (roster != null && roster.HasPlayers)
                    ReportAlivePlayers(roster.AliveCount);
                if (state == MatchState.InProgress)
                {
                    remainingSeconds = Mathf.Max(15f, settings.finalDuelSeconds);
                    SetState(MatchState.FinalDuel);
                    while (remainingSeconds > 0f && state == MatchState.FinalDuel)
                    {
                        remainingSeconds = Mathf.Max(0f, remainingSeconds - Time.deltaTime);
                        yield return null;
                    }
                    if (state == MatchState.FinalDuel)
                    {
                        int survivors = roster != null ? roster.AliveCount : 0;
                        Finish(survivors == 1 ? "Last player standing" :
                            survivors > 1 ? "Final duel time expired — draw" : "No survivors");
                    }
                }
            }
        }

        public void Finish(string reason)
        {
            if (state == MatchState.Finished) return;
            StopAllCoroutines();
            SetState(MatchState.Finished);
            MatchEnded?.Invoke(string.IsNullOrWhiteSpace(reason) ? "Match finished" : reason);
        }

        private void SetState(MatchState next)
        {
            if (state == next) return;
            state = next;
            StateChanged?.Invoke(next);
        }
    }
}
