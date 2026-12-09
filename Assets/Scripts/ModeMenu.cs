
using UnityEngine;

public class ModeMenu : MonoBehaviour
{
    [Header("Main Menu")]
    public GameObject startBackgroundImage;

    [Header("Mode Panels")]
    public GameObject glossariesPanel;
    public GameObject sentencesPanel;
    public GameObject absoluteNecessityPanel;

    private void Start()
    {
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        startBackgroundImage.SetActive(true);

        glossariesPanel.SetActive(false);
        sentencesPanel.SetActive(false);
        absoluteNecessityPanel.SetActive(false);
    }

    public void BackToMainPanel()
    {
        ShowMainMenu();
    }
    public void OpenGlossaries()
    {
        ShowOnlyPanel(glossariesPanel);
    }

    public void OpenSentences()
    {
        ShowOnlyPanel(sentencesPanel);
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

        panel.SetActive(true);
    }
}
