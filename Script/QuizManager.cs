using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuizManager : MonoBehaviour
{
    [SerializeField] public GameObject[] questPanel; // Array of question panel
    [SerializeField] private AudioClip correctSound, wrongSound;
    [SerializeField] private int currentQuestionIndex = 0; // Index of the current question being displayed
    [SerializeField] private int score = 0;

    [SerializeField] private GameObject scorePanel; // The score panel to display after quiz completion
    [SerializeField] private TMP_Text scoreText; // The text component to display the final score
    [SerializeField] private GameObject[] correctImages; // Array of correct images for each question
    internal static object instance;
    // Reference to the audio source component

    [SerializeField] public AudioSource audioSource1;
    [SerializeField] public AudioSource audioSource2;
    // Reference to the button component
    public Button pauseUnpauseButton;

    void Start()
    {

        // Ensure the button has an onClick event listener
        if (pauseUnpauseButton != null)
        {
            pauseUnpauseButton.onClick.AddListener(ToggleAudio);
        }

        // Ensure score panel is initially inactive
        if (scorePanel != null)
        {
            scorePanel.SetActive(false);
        }

        // Ensure all correct images are initially inactive
        foreach (GameObject correctImage in correctImages)
        {
            correctImage.SetActive(false);
        }

        // Initialize quiz game
        DisplayQuestion(currentQuestionIndex);
    }

    // Method to toggle audio pause/unpause
    void ToggleAudio()
    {
        if (audioSource1.isPlaying)
        {
            audioSource1.Pause();
            Debug.Log("Audio paused");
        }
        else
        {
            audioSource1.UnPause();
            Debug.Log("Audio unpaused");
        }
    }

    // Display the question panel for the specified question index
    void DisplayQuestion(int questionIndex)
    {
        // Ensure question index is within bounds
        if (questionIndex >= 0 && questionIndex < questPanel.Length)
        {
            // Deactivate the current question panel
            if (questionIndex > 0)
            {
                questPanel[questionIndex - 1].SetActive(false);
            }

            // Activate the question panel for the specified index
            questPanel[questionIndex].SetActive(true);
        }
        else
        {
            Debug.LogWarning("No question panel found at index: " + questionIndex);
        }
    }

    // Called when an option button is clicked
    public void OnAnswerButtonClicked(int answerIndex)
    {
        // Check if the answer is correct
        bool isCorrect = (answerIndex == 0);

        // Update score if the answer is correct
        if (isCorrect)
        {
            score++;
        }
        else
        {
            // Display the correct image for the current question if the answer is incorrect
            if (currentQuestionIndex < correctImages.Length)
            {
                correctImages[currentQuestionIndex].SetActive(true);
            }

        }

        StartCoroutine(StayAtCurrentPanelAndMoveToNextQuestion());
    }

    // Coroutine to stay at the current panel for 2 seconds before moving to the next question
    IEnumerator StayAtCurrentPanelAndMoveToNextQuestion()
    {
        // Wait for 2 seconds
        yield return new WaitForSeconds(3f);

        // Hide the correct image
        if (currentQuestionIndex < correctImages.Length)
        {
            correctImages[currentQuestionIndex].SetActive(false);
        }

        // Move to the next question panel
        currentQuestionIndex++;
        if (currentQuestionIndex < questPanel.Length)
        {
            DisplayQuestion(currentQuestionIndex);
        }
        else
        {
            // Add your logic for quiz completion
            Debug.Log("Quiz completed!");
            DisplayScorePanel();
        }
    }

    void DisplayScorePanel()
    {

        if (scorePanel != null)
        {
            // Activate the result panel
            scorePanel.SetActive(true);

            // Set the total score text on the result panel
            TMP_Text panelScoreText = scorePanel.GetComponentInChildren<TMP_Text>();
            if (panelScoreText != null)
            {
                panelScoreText.text = score.ToString() + "/10";
            }
            else
            {
                Debug.LogError("Total score text not found on the result panel.");
            }
        }
        else
        {
            Debug.LogError("Result panel reference not assigned in the inspector.");
        }

        // Play audioSource2 and stop audioSource1
        if (audioSource1 != null)
        {
            audioSource1.Stop();
        }
        else
        {
            Debug.LogError("audioSource1 reference not assigned.");
        }

        if (audioSource2 != null)
        {
            audioSource2.Play();
        }
        else
        {
            Debug.LogError("audioSource2 reference not assigned.");
        }
    }

}
