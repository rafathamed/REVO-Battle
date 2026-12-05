using System;
using System.Collections;
using UnityEngine;

namespace RevoBattle.Core
{
    public enum MatchState { Waiting, Warmup, InProgress, FinalDuel, Finished }

    public sealed class MatchFlowController : MonoBehaviour
    {
        [SerializeField] private MatchSettings settings;
        [SerializeField] private MatchState state = MatchState.Waiting;
        [SerializeField] private float remainingSeconds;
        public MatchState State => state;
        public float RemainingSeconds => Mathf.Max(0f, remainingSeconds);
        public event Action<MatchState> StateChanged;
        public event Action<string> MatchEnded;

        public void BeginMatch()
        {
            if (state != MatchState.Waiting || settings == null) return;
            remainingSeconds = settings.DurationSeconds;
            SetState(MatchState.Warmup);
            StartCoroutine(RunMatch());
        }

        public void ReportAlivePlayers(int alive)
        {
            if (state != MatchState.InProgress && state != MatchState.FinalDuel) return;
            if (alive <= 1) Finish(alive == 1 ? "Last player standing" : "No survivors");
        }

        private IEnumerator RunMatch()
        {
            yield return new WaitForSeconds(settings.warmupSeconds);
            if (state != MatchState.Warmup) yield break;
            SetState(MatchState.InProgress);
            while (remainingSeconds > 0f && state == MatchState.InProgress)
            {
                remainingSeconds = Mathf.Max(0f, remainingSeconds - Time.deltaTime);
                yield return null;
            }
            if (state == MatchState.InProgress) SetState(MatchState.FinalDuel);
        }

        public void Finish(string reason)
        {
            if (state == MatchState.Finished) return;
            SetState(MatchState.Finished);
            MatchEnded?.Invoke(reason);
        }

        private void SetState(MatchState next) { state = next; StateChanged?.Invoke(next); }
    }
}
