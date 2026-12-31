
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource ambientSource;
    public AudioSource soundEffectsSource;

    [Header("Sound Effects")]
    public AudioClip correctAnswerSound;
    public AudioClip wrongAnswerSound;
    public AudioClip redeemPrizeSound;
    public AudioClip clickButtonSound;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        ambientSource.loop = true;
        ambientSource.Play();
    }

    public void PlayCorrectAnswer()
    {
        soundEffectsSource.PlayOneShot(correctAnswerSound);
    }

    public void PlayWrongAnswer()
    {
        soundEffectsSource.PlayOneShot(wrongAnswerSound);
    }

    public void PlayRedeemPrize()
    {
        soundEffectsSource.PlayOneShot(redeemPrizeSound);
    }

    public void PlayClickButton()
    {
        soundEffectsSource.PlayOneShot(clickButtonSound);
    }
}
