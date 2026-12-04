using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles the main menu button actions: restart the current scene, return to the main menu, and quit the application.
/// </summary>
public class MenuBotones : MonoBehaviour
{
    /// <summary>Reloads the currently active scene. Useful for restarting the level after winning or losing.</summary>
    public void Reiniciar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>Loads the main menu scene named "MenuInicio".</summary>
    public void IrAlMenu()
    {
        SceneManager.LoadScene("MenuInicio");
    }

    /// <summary>closes the game application.</summary>
    public void Salir()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
