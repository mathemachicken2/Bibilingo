
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ModeMenu : MonoBehaviour
{
    [Header("Main Menu")]
    public GameObject startBackgroundImage;

    [Header("Lesson Panels")]
    public GameObject glossariesPanel;
    public GameObject sentencesPanel;
    public GameObject absoluteNecessityPanel;

    [Header("Quiz Managers")]
    public GlossaryTest glossaryQuiz;
    public GlossaryTest sentencesQuiz;

    [Header("Prize Panel")]
    public GameObject prizePanel;

    [Header("First Prize")]
    public GameObject firstPrizeGroup;
    public Button firstPrizeButton;

    [Header("Second Prize")]
    public GameObject secondPrizeGroup;

    [Header("Back Button")]
    public Button backToDashboardButton;

    private bool glossariesCompleted = false;
    private bool sentencesCompleted = false;

    public GameObject prizeRevealImage;

    private Coroutine prizeCoroutine;

    private void Start()
    {
        ShowMainMenu();

        prizeRevealImage.SetActive(false);
       

        prizePanel.SetActive(false);

        firstPrizeGroup.SetActive(false);
        secondPrizeGroup.SetActive(false);
        backToDashboardButton.gameObject.SetActive(false);

        firstPrizeButton.onClick.AddListener(ShowSecondPrize);
        backToDashboardButton.onClick.AddListener(ShowMainMenu);
    }

    public void ShowMainMenu()
    {
        ResetAllProgress();

        prizeRevealImage.SetActive(false);

        startBackgroundImage.SetActive(true);

        glossariesPanel.SetActive(false);
        sentencesPanel.SetActive(false);
        absoluteNecessityPanel.SetActive(false);
        prizePanel.SetActive(false);
    }

    public void BackToMainPanel()
    {
        ResetAllProgress();
        ShowMainMenu();
    }

    public void OpenGlossaries()
    {
        backToDashboardButton.gameObject.SetActive(false);

        ShowOnlyPanel(glossariesPanel);

        glossaryQuiz.StartNewAttempt();
    }

    public void OpenSentences()
    {
        backToDashboardButton.gameObject.SetActive(false);

        ShowOnlyPanel(sentencesPanel);

        sentencesQuiz.StartNewAttempt();
    }

    public void OpenAbsoluteNecessity()
    {
        ShowOnlyPanel(absoluteNecessityPanel);
    }

    private void ShowOnlyPanel(GameObject panel)
    {
        startBackgroundImage.SetActive(false);

        glossariesPanel.SetActive(false);
        sentencesPanel.SetActive(false);
        absoluteNecessityPanel.SetActive(false);
        prizePanel.SetActive(false);

        panel.SetActive(true);
    }

    public void LessonCompleted(bool isGlossary)
    {
        backToDashboardButton.gameObject.SetActive(false);

        if (isGlossary)
        {
            glossariesCompleted = true;
        }
        else
        {
            sentencesCompleted = true;
        }

        bool bothCompleted = glossariesCompleted && sentencesCompleted;

        if (isGlossary)
        {
            glossaryQuiz.ShowCompletionButtons(
                !bothCompleted,
                bothCompleted
            );
        }
        else
        {
            sentencesQuiz.ShowCompletionButtons(
                !bothCompleted,
                bothCompleted
            );
        }
    }

    public void ResetAllProgress()
    {
        glossariesCompleted = false;
        sentencesCompleted = false;

        glossaryQuiz.ResetProgress();
        sentencesQuiz.ResetProgress();

        Debug.Log("All lesson progress reset!");
    }

    public void OpenOtherLesson(bool completedGlossaries)
    {
        Debug.Log("OpenOtherLesson called!");
        Debug.Log("Completed Glossaries: " + completedGlossaries);

        if (completedGlossaries)
        {
            Debug.Log("Opening Sentences");
            OpenSentences();
        }
        else
        {
            Debug.Log("Opening Glossaries");
            OpenGlossaries();
        }
    }

    public void OpenPrizePanel()
    {
        ShowOnlyPanel(prizePanel);

        prizeRevealImage.SetActive(true);

        firstPrizeGroup.SetActive(true);
        secondPrizeGroup.SetActive(false);
        backToDashboardButton.gameObject.SetActive(false);
    }

    private void ShowSecondPrize()
    {
        firstPrizeGroup.SetActive(false);
        secondPrizeGroup.SetActive(true);

        StartCoroutine(ShowDashboardAfterDelay());
    }

    private IEnumerator ShowDashboardAfterDelay()
    {
        yield return new WaitForSeconds(3f);

        backToDashboardButton.gameObject.SetActive(true);
    }



}
