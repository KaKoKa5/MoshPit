using Helteix.Tools.Phases;

namespace Core.GamePhase
{
    public class CombatPhase : PhaseCompletionSource<bool>
    {
        public CombatRuntime Combat { get; }

        public CombatPhase(CombatRuntime combat)
        {
            Combat = combat;
        }
    }
}
