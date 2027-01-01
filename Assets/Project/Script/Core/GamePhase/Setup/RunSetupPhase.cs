using System.Threading;
using Helteix.Tools.Phases;
using UnityEngine;

namespace Core.GamePhase
{
    public class RunSetupPhase : Phase<bool>
    {
        protected override async Awaitable<bool> Execute(CancellationToken token)
        {
            await Awaitable.NextFrameAsync(token);
            return true;
        }
    }
}
