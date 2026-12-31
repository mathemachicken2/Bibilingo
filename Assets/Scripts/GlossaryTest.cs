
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

    [Header("Lesson Settings")]
    public ModeMenu modeMenu;

    public bool isGlossaryLesson = true;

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
    public TMP_Text scoreText;

    public Button nextLessonButton;
    public Button redeemPrizeButton;

    private int currentQuestionIndex = 0;
    private int correctAnswers = 0;
    private bool hasAnswered = false;
    private bool initialized = false;

    public Button glossaryNextLessonButton;
    public Button sentencesNextLessonButton;

    private void Start()
    {

        correctImage.SetActive(false);
        correctText.gameObject.SetActive(false);

        wrongImage.SetActive(false);
        wrongText.gameObject.SetActive(false);

        completionPanel.SetActive(false);

        for (int i = 0; i < answerButtons.Length; i++)
        {
            int optionIndex = i;

            answerButtons[i].onClick.AddListener(
                () => SelectAnswer(optionIndex)
            );
        }

        glossaryNextLessonButton.onClick.RemoveAllListeners();
        sentencesNextLessonButton.onClick.RemoveAllListeners();

        glossaryNextLessonButton.onClick.AddListener(
            () => modeMenu.OpenOtherLesson(true)
        );

        sentencesNextLessonButton.onClick.AddListener(
            () => modeMenu.OpenOtherLesson(false)
        );

        redeemPrizeButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlayRedeemPrize();
            modeMenu.OpenPrizePanel();
        });

        initialized = true;

        ShowQuestion();
    }

    public void StartNewAttempt()
    {
        currentQuestionIndex = 0;
        correctAnswers = 0;
        hasAnswered = false;

        correctImage.SetActive(false);
        correctText.gameObject.SetActive(false);

        wrongImage.SetActive(false);
        wrongText.gameObject.SetActive(false);

        completionPanel.SetActive(false);

        frenchWordText.gameObject.SetActive(true);

        foreach (Button button in answerButtons)
        {
            button.gameObject.SetActive(true);
            button.interactable = true;
        }

        ShowCompletionButtons(false, false);

        if (initialized)
        {
            ShowQuestion();
        }
    }

    public void ShowCompletionButtons(bool showNextLesson, bool showRedeemPrize)
    {
        glossaryNextLessonButton.gameObject.SetActive(
            showNextLesson && isGlossaryLesson
        );

        sentencesNextLessonButton.gameObject.SetActive(
            showNextLesson && !isGlossaryLesson
        );

        redeemPrizeButton.gameObject.SetActive(showRedeemPrize);
    }

    private void ShowQuestion()
    {
        hasAnswered = false;

        if (currentQuestionIndex >= questions.Length)
        {
            FinishTest();
            return;
        }

        GlossaryQuestion question = questions[currentQuestionIndex];

        frenchWordText.text = question.frenchWord;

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
        if (hasAnswered)
            return;

        hasAnswered = true;

        foreach (Button button in answerButtons)
        {
            button.interactable = false;
        }

        GlossaryQuestion question = questions[currentQuestionIndex];

        if (selectedIndex == question.correctAnswerIndex)
        {
            correctAnswers++;

            AudioManager.Instance.PlayCorrectAnswer();

            correctImage.SetActive(true);
            correctText.gameObject.SetActive(true);
        }
        else
        {

            AudioManager.Instance.PlayWrongAnswer();
            wrongImage.SetActive(true);
            wrongText.gameObject.SetActive(true);
        }

        StartCoroutine(NextQuestion());
    }

    private IEnumerator NextQuestion()
    {
        yield return new WaitForSeconds(feedbackDuration);

        correctImage.SetActive(false);
        correctText.gameObject.SetActive(false);

        wrongImage.SetActive(false);
        wrongText.gameObject.SetActive(false);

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

        scoreText.text = "Your score: " + correctAnswers + "/" + questions.Length;

        completionPanel.SetActive(true);

        modeMenu.LessonCompleted(isGlossaryLesson);
    }

    public void ResetProgress()
    {
        StopAllCoroutines();

        currentQuestionIndex = 0;
        correctAnswers = 0;
        hasAnswered = false;

        correctImage.SetActive(false);
        correctText.gameObject.SetActive(false);

        wrongImage.SetActive(false);
        wrongText.gameObject.SetActive(false);

        completionPanel.SetActive(false);

        frenchWordText.gameObject.SetActive(true);

        foreach (Button button in answerButtons)
        {
            button.gameObject.SetActive(true);
            button.interactable = true;
        }

        ShowCompletionButtons(false, false);
    }
}
