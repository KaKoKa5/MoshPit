using UnityEngine;

namespace Core.Data
{
    [CreateAssetMenu(menuName = "MoshPit/Rhythm Settings")]
    public class RhythmSettingsData : ScriptableObject
    {
        [field: SerializeField, Min(0.001f)] public float PerfectWindow { get; private set; } = 0.05f;
        [field: SerializeField, Min(0.001f)] public float VeryGoodWindow { get; private set; } = 0.10f;
        [field: SerializeField, Min(0.001f)] public float GoodWindow { get; private set; } = 0.15f;
        [field: SerializeField, Min(0.1f)] public float ApproachDuration { get; private set; } = 1f;
        [field: SerializeField, Range(-0.2f, 0.2f)] public float InputOffset { get; private set; }

        public float ApproachForSpeed(float speed)
        {
            return Mathf.Clamp(ApproachDuration / Mathf.Max(0.1f, speed), 0.2f, 3f);
        }

        private void OnValidate()
        {
            PerfectWindow = Mathf.Max(0.001f, PerfectWindow);
            VeryGoodWindow = Mathf.Max(PerfectWindow, VeryGoodWindow);
            GoodWindow = Mathf.Max(VeryGoodWindow, GoodWindow);
            ApproachDuration = Mathf.Max(0.1f, ApproachDuration);
        }
    }
}
