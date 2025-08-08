using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PortraitMode : MonoBehaviour
{
    void Start()
    {
        // Set the screen orientation to portrait
        Screen.orientation = ScreenOrientation.Portrait;

        // Optional: Force the orientation change immediately after a short delay
        StartCoroutine(ForcePortrait());
    }

    // This coroutine forces the orientation change after a short delay
    private IEnumerator ForcePortrait()
    {
        yield return new WaitForSeconds(0.1f);
        Screen.orientation = ScreenOrientation.Portrait;
    }

    void Update()
    {
        // Ensure the screen remains in portrait mode (optional)
        if (Screen.orientation != ScreenOrientation.Portrait)
        {
            Screen.orientation = ScreenOrientation.Portrait;
        }
    }
}
