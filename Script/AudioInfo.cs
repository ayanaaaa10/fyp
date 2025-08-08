using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class AudioInfo : MonoBehaviour
{
    public List<AudioSource> audioSources; // List to hold references to all AudioSource components
    public List<Button> playButtons; // List to hold references to all Play buttons
    public Button muteButton; // Single Mute button

    void Start()
    {
        // Check if the number of AudioSource components matches the number of Play buttons
        if (audioSources.Count != playButtons.Count)
        {
            Debug.LogError("Number of audio sources must match the number of play buttons!");
            return;
        }

        // Add event listeners to each Play button
        for (int i = 0; i < playButtons.Count; i++)
        {
            int index = i; // Capture the index for the closure
            playButtons[i].onClick.AddListener(() => PlaySound(index));
        }

        // Add event listener to the Mute button
        muteButton.onClick.AddListener(StopAllSounds);

    }

    void PlaySound(int index)
    {
        if (!audioSources[index].isPlaying)
        {
            audioSources[index].Play();
        }
    }

    void StopAllSounds()
    {
        foreach (var audioSource in audioSources)
        {
            if (audioSource.isPlaying)
            {
                audioSource.Stop();
            }
        }
    }
}
