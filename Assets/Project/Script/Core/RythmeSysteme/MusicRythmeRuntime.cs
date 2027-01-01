using UnityEngine;

namespace Core.RythmeSysteme
{
    public class MusicRythmeRuntime : MonoBehaviour
    {
        [SerializeField] private AudioSource audioSource;
        
        private double startTime;
        
        public double MusicTime => AudioSettings.dspTime - startTime;

        public void PlayMusic(AudioClip clip)
        {
            audioSource.clip = clip;
            audioSource.loop = false;
            audioSource.pitch = 1f;
            
            startTime = AudioSettings.dspTime +1;
            audioSource.PlayScheduled(startTime);
        }
    }
}
