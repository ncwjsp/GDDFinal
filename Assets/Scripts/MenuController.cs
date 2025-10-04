using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    // Scene names for each game
    private const string DRIVING_GAME_SCENE = "Challenge 1";
    private const string FLYING_GAME_SCENE = "Challenge 3";
    private const string SUMO_GAME_SCENE = "Challenge 4";
    private const string MAIN_MENU_SCENE = "MainMenu";

    // Load the driving game (Mad Driver)
    public void LoadDrivingGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(DRIVING_GAME_SCENE);
    }

    // Load the flying game (Fly Like a Bird)
    public void LoadFlyingGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(FLYING_GAME_SCENE);
    }

    // Load the sumo game (I'm a Sumo and a Ball)
    public void LoadSumoGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(SUMO_GAME_SCENE);
    }

    // Return to main menu
    public void ReturnToMainMenu()
    {
        // Resume game time before returning to menu
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(MAIN_MENU_SCENE);
    }

    // Exit the game
    public void ExitGame()
    {
        Debug.Log("Exiting game...");
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
