using System;
using Helteix.Tools.Phases;
using UnityEngine;

namespace Utilities
{
    public static class PhaseFlow
    {
        public static async Awaitable Run<T>(Func<Awaitable> onSuccess)
            where T : PhaseCompletionSource<bool>, new()
        {
            var phase = new T();
            var completed = await phase.Run();

            if (completed)
            {
                Debug.Log($"{typeof(T).Name} Completed");
                await onSuccess();
            }
        }
    }
}