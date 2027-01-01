using Core.Data;
using Helteix.Tools.Phases;

namespace Core.GamePhase
{
    public class FestivalSetupPhase : PhaseCompletionSource<bool>
    {
        public FestivalData Festival { get; }
        public int ArtistCount { get; }

        public FestivalSetupPhase(FestivalData festival, int artistCount)
        {
            Festival = festival;
            ArtistCount = artistCount;
        }
    }
}
