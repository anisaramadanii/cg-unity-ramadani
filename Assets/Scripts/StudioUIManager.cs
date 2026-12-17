using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class StudioUIManager : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject controlsPanel;

    public static bool IsMenuOpen { get; private set; }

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

    public void StartStudio()
    {
        mainMenuPanel.SetActive(false);
        controlsPanel.SetActive(false);
        IsMenuOpen = false;
    }

    public void ShowControls()
    {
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

    public void RestartStudio()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name);
    }
}