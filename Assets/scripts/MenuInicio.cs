using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Controls the main menu UI, including starting the game, credits, returning to the menu, and quitting the aplication.
/// </summary>
public class MenuInicio : MonoBehaviour
{
    /// <summary>Stores the main menu panel.</summary>
    public GameObject panelMenu;

    /// <summary>Stores the credits panel.</summary>
    public GameObject panelCreditos;

    /// <summary>Initializes the menu by showing the main menu panel at start.</summary>
    void Start()
    {
        MostrarMenu();
    }

    /// <summary>Loads the game scene when the player selects the play button.</summary>
    public void Jugar()
    {
        SceneManager.LoadScene("light park");
    }

    /// <summary>Hides the main menu and display the credits panel.</summary>
    public void MostrarCreditos()
    {
        panelMenu.SetActive(false);
        panelCreditos.SetActive(true);
    }

    /// <summary>Display the main menu and hides the credits panel.</summary>
    public void MostrarMenu()
    {
        panelMenu.SetActive(true);
        panelCreditos.SetActive(false);
    }

    /// <summary>
    /// Quits the application.
    /// In the Unity Editor, it also stops Play Mode.
    /// </summary>
    public void Salir()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}