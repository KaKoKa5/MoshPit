using Helteix.Tools.Phases;

namespace Core.GamePhase
{
    public class CombatPhase : PhaseCompletionSource<bool>
    {
        public CombatRuntime Combat { get; }
        public PlayerRuntime Player { get; }

        public CombatPhase(CombatRuntime combat, PlayerRuntime player)
        {
            Combat = combat;
            Player = player;
        }
    }
}
