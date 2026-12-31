using System.Threading;
using Helteix.Tools.Phases;
using UnityEngine;

namespace Core.GamePhase
{
    public class FestivalEndPhase : Phase<bool>
    {
        protected override async Awaitable<bool> Execute(CancellationToken token)
        {
            // Temporary: advance on the next frame until this system is implemented.
            await Awaitable.NextFrameAsync(token);
            return true;
        }
    }
}
