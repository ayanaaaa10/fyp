using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChangeInfo : MonoBehaviour
{
    [SerializeField] private Button rightButton; // Button to switch to the next panel
    [SerializeField] private Button leftButton; // Button to switch to the previous panel
    [SerializeField] private GameObject[] panels; // Array of panels to switch between

    private int currentPanelIndex = 0; // Index of the current panel being displayed

    void Start()
    {
        rightButton.onClick.AddListener(OnRightButtonClicked); // Add click listener to the right button
        leftButton.onClick.AddListener(OnLeftButtonClicked); // Add click listener to the left button

        UpdatePanelVisibility();
    }

    void OnRightButtonClicked()
    {
        SwitchPanel(1);
    }

    void OnLeftButtonClicked()
    {
        SwitchPanel(-1);
    }

    void SwitchPanel(int direction)
    {
        if (panels.Length == 0) return; // Ensure there are panels to switch

        // Deactivate the current panel
        panels[currentPanelIndex].SetActive(false);

        // Increment or decrement the panel index and wrap around if necessary
        currentPanelIndex = (currentPanelIndex + direction + panels.Length) % panels.Length;

        // Activate the new panel
        panels[currentPanelIndex].SetActive(true);
    }

    void UpdatePanelVisibility()
    {
        // Only the current panel should be active
        for (int i = 0; i < panels.Length; i++)
        {
            panels[i].SetActive(i == currentPanelIndex);
        }
    }
}
