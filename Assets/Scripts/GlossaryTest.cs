
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class GlossaryTest : MonoBehaviour
{
    [System.Serializable]
    public class GlossaryQuestion
    {
        public string frenchWord;

        [Header("English Answers")]
        public string[] answers = new string[3];

        [Header("Correct Answer")]
        [Range(0, 2)]
        public int correctAnswerIndex;
    }

    [Header("Question")]
    public TMP_Text frenchWordText;
    public Button[] answerButtons = new Button[3];

    [Header("Questions")]
    public GlossaryQuestion[] questions = new GlossaryQuestion[10];

    [Header("Correct Feedback")]
    public GameObject correctImage;
    public TMP_Text correctText;

    [Header("Wrong Feedback")]
    public GameObject wrongImage;
    public TMP_Text wrongText;

    [Header("Settings")]
    public float feedbackDuration = 1.5f;

    [Header("Completion")]
    public GameObject completionPanel;

    private int currentQuestionIndex = 0;
    private bool hasAnswered = false;

    private void Start()
    {
        // Hide feedback and completion objects
        correctImage.SetActive(false);
        correctText.gameObject.SetActive(false);

        wrongImage.SetActive(false);
        wrongText.gameObject.SetActive(false);

        if (completionPanel != null)
            completionPanel.SetActive(false);

        // Connect answer buttons
        for (int i = 0; i < answerButtons.Length; i++)
        {
            int optionIndex = i;

            answerButtons[i].onClick.AddListener(
                () => SelectAnswer(optionIndex)
            );
        }

        // Display first question
        ShowQuestion();
    }

    private void ShowQuestion()
    {
        hasAnswered = false;

        // Check if all questions are finished
        if (currentQuestionIndex >= questions.Length)
        {
            FinishTest();
            return;
        }

        GlossaryQuestion question = questions[currentQuestionIndex];

        // Display French word
        frenchWordText.text = question.frenchWord;

        // Display three English answers
        for (int i = 0; i < answerButtons.Length; i++)
        {
            TMP_Text buttonText =
                answerButtons[i].GetComponentInChildren<TMP_Text>();

            buttonText.text = question.answers[i];

            answerButtons[i].interactable = true;
        }
    }

    private void SelectAnswer(int selectedIndex)
    {
        // Prevent selecting multiple answers
        if (hasAnswered)
            return;

        hasAnswered = true;

        // Disable all buttons
        foreach (Button button in answerButtons)
        {
            button.interactable = false;
        }

        GlossaryQuestion question = questions[currentQuestionIndex];

        // Check answer
        if (selectedIndex == question.correctAnswerIndex)
        {
            correctImage.SetActive(true);
            correctText.gameObject.SetActive(true);
        }
        else
        {
            wrongImage.SetActive(true);
            wrongText.gameObject.SetActive(true);
        }

        // Move to next question after feedback
        StartCoroutine(NextQuestion());
    }

    private IEnumerator NextQuestion()
    {
        yield return new WaitForSeconds(feedbackDuration);

        // Hide feedback
        correctImage.SetActive(false);
        correctText.gameObject.SetActive(false);

        wrongImage.SetActive(false);
        wrongText.gameObject.SetActive(false);

        // Move forward
        currentQuestionIndex++;

        ShowQuestion();
    }

    private void FinishTest()
    {
        frenchWordText.gameObject.SetActive(false);

        foreach (Button button in answerButtons)
        {
            button.gameObject.SetActive(false);
        }

        if (completionPanel != null)
            completionPanel.SetActive(true);
    }
}
