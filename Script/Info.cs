using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Info : MonoBehaviour
{
    [SerializeField] private TMP_Text displayText; // UI Text component to display the text
    [SerializeField] private Button nextButton; // UI Button component to handle clicks
    [SerializeField] private Button backButton; // UI Button component to handle clicks
    [SerializeField] private string[] texts; // Array of texts to display
    [SerializeField] private float fadeDuration = 0.5f; // Duration for the fade effect


    private int currentIndex = 0; // Index of the current text being displayed
    private CanvasGroup canvasGroup;

    void Start()
    {
        canvasGroup = displayText.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = displayText.gameObject.AddComponent<CanvasGroup>();
        }

        if (texts.Length > 0)
        {
            displayText.text = texts[currentIndex];
        }

        nextButton.onClick.AddListener(OnNextButtonClicked); // Add click listener to the button
        backButton.onClick.AddListener(OnBackButtonClicked); // Add click listener to the button
        
    }


    void OnNextButtonClicked()
    {
        StartCoroutine(FadeText(1));
    }

    void OnBackButtonClicked()
    {
        StartCoroutine(FadeText(-1));
    }

    IEnumerator FadeText(int direction)
    {
        // Fade out the current text
        for (float t = 0; t < fadeDuration; t += Time.deltaTime)
        {
            canvasGroup.alpha = 1 - t / fadeDuration;
            yield return null;
        }
        canvasGroup.alpha = 0;

        // Increment or decrement the index and wrap around if necessary
        currentIndex = (currentIndex + direction + texts.Length) % texts.Length;
        displayText.text = texts[currentIndex];

        // Fade in the new text
        for (float t = 0; t < fadeDuration; t += Time.deltaTime)
        {
            canvasGroup.alpha = t / fadeDuration;
            yield return null;
        }
        canvasGroup.alpha = 1;
    }
}