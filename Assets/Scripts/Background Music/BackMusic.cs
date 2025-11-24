using UnityEngine;

public class BackMusic : MonoBehaviour
{
    public static BackMusic instance; // Singleton instance
    private AudioSource audioSource;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return; // Stop execution if this is a duplicate
        }

        // Get AudioSource (DO NOT disable it)
        audioSource = GetComponent<AudioSource>();
        audioSource.mute = true; // Mute instead of disabling
        audioSource.Stop(); // Ensure the AudioSource is stopped initially
    }

    public void StartMusic()
    {
        if (audioSource == null) return;

        audioSource.mute = false; // Unmute instead of enabling
        audioSource.enabled = true;
        audioSource.loop = true;

        // Play from the beginning
        audioSource.Stop(); // Stop any potential playback
        audioSource.Play(); // Start playing from the beginning
    }
}