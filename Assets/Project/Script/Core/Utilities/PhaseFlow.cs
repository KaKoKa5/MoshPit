using System;
using Helteix.Tools.Phases;
using UnityEngine;

namespace Utilities
{
    public static class PhaseFlow
    {
        public static Awaitable<bool> Run<T>() where T : Phase<bool>, new()
        {
            return Run(new T());
        }

        public static async Awaitable<bool> Run<T>(T phase) where T : Phase<bool>
        {
            Debug.Log($"Starting {typeof(T).Name}");
            var completed = await phase.Run();

            if (completed.value)
            {
                Debug.Log($"{typeof(T).Name} Completed");
                return true;
            }

            Debug.Log($"{typeof(T).Name} Failed");
            return false;
        }

        public static async Awaitable Run<T>(Func<Awaitable> onSuccess)
            where T : Phase<bool>, new()
        {
            if (await Run<T>())
                await onSuccess();
        }
    }
}
