using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles navigation between scenes (Main Menu, About, Credits, AR Scene).
/// Attach this script to a persistent manager object in each scene, 
/// or directly to the UI Buttons.
/// </summary>
public class SceneNavigator : MonoBehaviour
{
    // Public methods called by UI Buttons

    /// <summary>
    /// Loads the main Augmented Reality scene.
    /// </summary>
    public void LoadARScene()
    {
        // Replace "ARScene" with the actual name of your AR scene if different
        SceneManager.LoadScene("ARScene");
    }

    /// <summary>
    /// Loads the main menu scene.
    /// </summary>
    public void LoadMainMenu()
    {
        // Replace "MainMenuScene" with the actual name of your main menu scene
        SceneManager.LoadScene("MainMenuScene");
    }

    /// <summary>
    /// Loads the About page scene.
    /// </summary>
    public void LoadAboutPage()
    {
        // Replace "AboutScene" with the actual name of your about page scene
        SceneManager.LoadScene("AboutScene");
    }

    /// <summary>
    /// Loads the Credits page scene.
    /// </summary>
    public void LoadCreditsPage()
    {
        // Replace "CreditsScene" with the actual name of your credits page scene
        SceneManager.LoadScene("CreditScene");
    }

    /// <summary>
    /// Quits the application (only works in built applications, not Editor).
    /// </summary>
    public void QuitApplication()
    {
        UnityEngine.Debug.Log("Quitting Application...");
        Application.Quit();
    }
}