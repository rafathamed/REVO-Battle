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
        public float RemainingSeconds => remainingSeconds;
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
            if (state == MatchState.InProgress && alive <= 1) Finish(alive == 1 ? "Last player standing" : "No survivors");
            else if (state == MatchState.InProgress && remainingSeconds <= 0f && alive > 1) SetState(MatchState.FinalDuel);
        }

        private IEnumerator RunMatch()
        {
            yield return new WaitForSeconds(settings.warmupSeconds);
            SetState(MatchState.InProgress);
            while (remainingSeconds > 0f && state == MatchState.InProgress)
            {
                remainingSeconds -= Time.deltaTime;
                yield return null;
            }
            if (state == MatchState.InProgress) SetState(MatchState.FinalDuel);
            while (state == MatchState.FinalDuel) yield return null;
        }

        public void Finish(string reason) { if (state == MatchState.Finished) return; SetState(MatchState.Finished); MatchEnded?.Invoke(reason); }
        private void SetState(MatchState next) { state = next; StateChanged?.Invoke(next); }
    }
}
