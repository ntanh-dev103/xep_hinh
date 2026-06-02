using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Source")]
    public AudioSource sfxSource;

    [Header("Sound Effects")]
    public AudioClip moveClip;
    public AudioClip rotateClip;
    public AudioClip softDropClip;
    public AudioClip hardDropClip;
    public AudioClip clearLineClip;
    public AudioClip gameOverClip;
    public AudioClip buttonClip;

    private void Awake()
    {
        Instance = this;
    }

    public void PlayMove()
    {
        PlaySFX(moveClip);
    }

    public void PlayRotate()
    {
        PlaySFX(rotateClip);
    }

    public void PlaySoftDrop()
    {
        PlaySFX(softDropClip);
    }

    public void PlayHardDrop()
    {
        PlaySFX(hardDropClip);
    }

    public void PlayClearLine()
    {
        PlaySFX(clearLineClip);
    }

    public void PlayGameOver()
    {
        PlaySFX(gameOverClip);
    }

    public void PlayButton()
    {
        PlaySFX(buttonClip);
    }

    private void PlaySFX(AudioClip clip)
    {
        if (clip == null || sfxSource == null)
        {
            return;
        }

        sfxSource.PlayOneShot(clip);
    }
}