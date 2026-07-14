using UnityEngine;

public class FootstepSound : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip[] footstepSounds;

    public void PlayFootstep()
    {
        audioSource.PlayOneShot(
            footstepSounds[Random.Range(0, footstepSounds.Length)]
        );
    }
}