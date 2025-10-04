using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseMenuController : MonoBehaviour
{
    [Header("Pause Menu UI")]
    public GameObject pauseMenuPanel;
    
    private bool isPaused = false;
    private MenuController menuController;

    private void Start()
    {
        menuController = FindObjectOfType<MenuController>();
        
        // Hide pause menu initially
        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(false);
        }
    }

    private void Update()
    {
        // Check for Escape key press
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    // Pause the game and show menu
    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f; // Pause the game
        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(true);
        }
        
        // Optional: Lock cursor or show cursor
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    // Resume the game and hide menu
    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f; // Resume the game
        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(false);
        }
        
        // Optional: Hide cursor or lock cursor
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Restart the current scene
    public void RestartGame()
    {
        Time.timeScale = 1f; // Reset time scale
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    // Return to main menu
    public void BackToMainMenu()
    {
        Time.timeScale = 1f; // Reset time scale
        if (menuController != null)
        {
            menuController.ReturnToMainMenu();
        }
        else
        {
            // Fallback if MenuController not found
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        }
    }
}
