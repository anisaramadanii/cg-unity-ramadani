using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

public class StudioUIManager : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject controlsPanel;

    public AudioSource soundEffectsSource;
    public AudioClip buttonClickSound;

    public static bool IsMenuOpen { get; private set; }

    private bool isRestarting;

    void Start()
    {
        ShowMainMenu();
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ShowMainMenu();
        }
    }

    public void PlayButtonSound()
    {
        if (soundEffectsSource != null &&
            buttonClickSound != null)
        {
            soundEffectsSource.PlayOneShot(buttonClickSound);
        }
    }

    public void StartStudio()
    {
        PlayButtonSound();

        mainMenuPanel.SetActive(false);
        controlsPanel.SetActive(false);
        IsMenuOpen = false;
    }

    public void ShowControls()
    {
        PlayButtonSound();

        mainMenuPanel.SetActive(false);
        controlsPanel.SetActive(true);
        IsMenuOpen = true;
    }

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        controlsPanel.SetActive(false);
        IsMenuOpen = true;
    }

    public void BackToMenu()
    {
        PlayButtonSound();
        ShowMainMenu();
    }

    public void RestartStudio()
    {
        if (isRestarting) return;

        isRestarting = true;
        PlayButtonSound();
        StartCoroutine(RestartAfterSound());
    }

    private IEnumerator RestartAfterSound()
    {
        yield return new WaitForSecondsRealtime(0.7f);

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name);
    }
}