using Core.Music;
using Core.Utilities;
using Helteix.Tools.Phases.Listeners;
using UnityEngine;

namespace Core.GamePhase
{
    public class CombatPhaseRuntime : MonoPhaseListener<CombatPhase>
    {
        private CombatPhase currentPhase;
        private CombatLogic logic;

        public CombatRuntime Combat => currentPhase?.Combat;
        public PlayerRuntime Player => currentPhase?.Player;
        public string Feedback { get; private set; }

        protected override void OnPhaseBegin(CombatPhase phase)
        {
            base.OnPhaseBegin(phase);
            currentPhase = phase;
            logic = new CombatLogic(phase.Combat, phase.Player);
            Feedback = "GET READY";
        }

        public void ResolveNote(TimingResult timing, TypeOfEnum.NoteType? note, bool hasDefense)
        {
            if (currentPhase == null)
                return;

            Feedback = logic.Resolve(timing, note, hasDefense);

            if (!currentPhase.Player.IsAlive)
                Complete(false);
        }

        // Debug button: does not finish the song after the last KO anymore.
        public void EnnemieDown()
        {
            if (currentPhase == null)
                return;

            logic.DebugKnockOut();
            Feedback = currentPhase.Combat.IsBonus ? "BONUS!" : "KO";
        }

        public void FinishSong()
        {
            if (currentPhase == null)
                return;

            Complete(currentPhase.Player.IsAlive && currentPhase.Combat.IsBonus);
        }

        public void Defeat() => Complete(false);

        private void Complete(bool result)
        {
            var phase = currentPhase;
            if (phase == null)
                return;

            currentPhase = null;
            phase.SetResult(result);
        }

        protected override void OnPhaseEnd(CombatPhase phase)
        {
            base.OnPhaseEnd(phase);
            currentPhase = null;
            logic = null;
            Debug.Log("Finished Combat Phase");
        }
    }
}
