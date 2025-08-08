using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HoverSound : MonoBehaviour
{
    private AudioSource audioSource;

    // Start is called before the first frame update
    void Start()
    {
        // Get the AudioSource component attached to this object
        audioSource = GetComponent<AudioSource>();

        // Ensure there's an AudioSource component
        if (audioSource == null)
        {
            Debug.LogError("No AudioSource component found on this game object. Please add one.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnMouseEnter()
    {
        // Play the sound when the mouse enters the object's area
        if (audioSource != null)
        {
            audioSource.Play();
        }
    }

    void OnMouseExit()
    {
        // Stop the sound when the mouse exits the object's area
        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }
}
