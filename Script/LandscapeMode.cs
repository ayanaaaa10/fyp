using System.Collections;
using UnityEngine;

public class LandscapeMode : MonoBehaviour
{
    void Start()
    {
        // Set the screen orientation to landscape
        Screen.orientation = ScreenOrientation.LandscapeLeft;

        // Optional: Force the orientation change immediately after a short delay
        StartCoroutine(ForceLandscape());
    }

    // This coroutine forces the orientation change after a short delay
    private IEnumerator ForceLandscape()
    {
        yield return new WaitForSeconds(0.1f);
        Screen.orientation = ScreenOrientation.LandscapeLeft;
    }

    void Update()
    {
        // Update method can be removed if not used
    }
}
