
using UnityEngine;
using System.Collections;

public class ImageFlip : MonoBehaviour
{
    public float waitBetweenFlips = 1f;

    private RectTransform rectTransform;
    private Vector3 originalScale;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        originalScale = rectTransform.localScale;

        StartCoroutine(FlipImage());
    }

    private IEnumerator FlipImage()
    {
        while (true)
        {
            yield return new WaitForSeconds(waitBetweenFlips);

            // Mirror image horizontally
            rectTransform.localScale = new Vector3(
                -originalScale.x,
                originalScale.y,
                originalScale.z
            );

            yield return new WaitForSeconds(waitBetweenFlips);

            // Return to original appearance
            rectTransform.localScale = originalScale;
        }
    }
}
