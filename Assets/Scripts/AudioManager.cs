using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance {get; private set;}
    
    [Header("Main audio source")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Main audio clip")]
    public AudioClip mainMenuBGM;
    public AudioClip gameplayBGM;

    [Header("Main SFX clip")]
    public AudioClip dropSFX;
    public AudioClip clickSFX;
    public AudioClip gameOverSFX;
    public AudioClip lineClearSFX;
    public AudioClip rotationSFX;
    public AudioClip holdSFX;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        GameManager.Instance.OnStateChanged += HandleBGM;
    }

    private void HandleBGM(GameState state)
    {
        switch (state)
        {
            case GameState.MainMenu:
            PlayMusic(mainMenuBGM);
            break;
            case GameState.Playing:
            PlayMusic(gameplayBGM);
            break;
            case GameState.GameOver:
            musicSource.Stop();
            // PlayMusic(gameOverSFX);
            break;
        }
    }

    private void PlayMusic(AudioClip clip)
    {
        if(clip==null) return;
        if(musicSource.clip == clip && musicSource.isPlaying) return;

        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        if(clip==null)return;
        sfxSource.PlayOneShot(clip);
    }

    public void PlayClick() => PlaySFX(clickSFX);
    public void PlayDrop() => PlaySFX(dropSFX);
    public void PlayClearLine() => PlaySFX(lineClearSFX);

    public void PlayHold() => PlaySFX(holdSFX);
    public void PlayRotation() => PlaySFX(rotationSFX);

    public void PlayGameOver() => PlaySFX(gameOverSFX);

    public void QuitGame() => Application.Quit();

}
