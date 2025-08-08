using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Instruction : MonoBehaviour
{
    void Start()
    {
        // Show the panel when the scene starts
        gameObject.SetActive(true);

        // Start a coroutine to hide the panel after 8 seconds
        StartCoroutine(HidePanelAfterDelay(5f));
    }

    IEnumerator HidePanelAfterDelay(float delay)
    {
        // Wait for the specified delay
        yield return new WaitForSeconds(delay);

        // Hide the panel
        gameObject.SetActive(false);
    }
}
