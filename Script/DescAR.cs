using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Vuforia;

public class DescAR : MonoBehaviour
{
    public GameObject panelToToggle; // Assign your description panel here in the Inspector

    public void TogglePanel()
    {
        if (panelToToggle != null)
        {
            panelToToggle.SetActive(!panelToToggle.activeSelf);
        }
    }

}
