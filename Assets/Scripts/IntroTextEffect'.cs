
using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class IntroTextEffect : MonoBehaviour
{
    [Header("Texts")]
    public TMP_Text headerText;
    public TMP_Text firstText;
    public TMP_Text secondText;

    [Header("Buttons")]
    public Button[] modeButtons;

    [Header("Fade Settings")]
    public float headerFadeDuration = 2f;

    [Header("Typing Settings")]
    public float characterDelay = 0.05f;
    public float delayBetweenTexts = 1f;

    private void Start()
    {
        // Hide header
        SetTextAlpha(headerText, 0f);

        // Hide intro texts
        firstText.maxVisibleCharacters = 0;
        secondText.maxVisibleCharacters = 0;

        // Hide buttons
        foreach (Button button in modeButtons)
        {
            SetButtonAlpha(button, 0f);
            button.interactable = false;
        }

        StartCoroutine(PlayIntro());
    }

    private IEnumerator PlayIntro()
    {
        // Fade in header only
        float elapsed = 0f;

        while (elapsed < headerFadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Clamp01(elapsed / headerFadeDuration);

            SetTextAlpha(headerText, alpha);

            yield return null;
        }

        SetTextAlpha(headerText, 1f);

        // Type first text
        yield return StartCoroutine(TypeText(firstText));

        // Wait before second text
        yield return new WaitForSeconds(delayBetweenTexts);

        // Type second text
        yield return StartCoroutine(TypeText(secondText));

        // Fade in buttons one at a time
        foreach (Button button in modeButtons)
        {
            button.interactable = true;

            float buttonFadeDuration = 0.5f;
            float buttonElapsed = 0f;

            while (buttonElapsed < buttonFadeDuration)
            {
                buttonElapsed += Time.deltaTime;

                float alpha = Mathf.Clamp01(buttonElapsed / buttonFadeDuration);

                SetButtonAlpha(button, alpha);

                yield return null;
            }

            SetButtonAlpha(button, 1f);

            // Wait before showing the next button
            yield return new WaitForSeconds(0.5f);
        }
    }

    private IEnumerator TypeText(TMP_Text text)
    {
        text.ForceMeshUpdate();
        text.maxVisibleCharacters = 0;

        int totalCharacters = text.textInfo.characterCount;

        for (int i = 0; i <= totalCharacters; i++)
        {
            text.maxVisibleCharacters = i;
            yield return new WaitForSeconds(characterDelay);
        }
    }

    private void SetTextAlpha(TMP_Text text, float alpha)
    {
        Color color = text.color;
        color.a = alpha;
        text.color = color;
    }


    private void SetButtonAlpha(Button button, float alpha)
    {
        TMP_Text buttonText = button.GetComponentInChildren<TMP_Text>();

        if (buttonText != null)
        {
            SetTextAlpha(buttonText, alpha);
        }
    }
}
