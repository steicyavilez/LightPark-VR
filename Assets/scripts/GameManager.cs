using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// Manages the main logic, timer, collected objects, win/lose condictions, and UI updates.
/// </summary>
public class GameManager : MonoBehaviour
{
    /// <summary> Stores the single instance of the GameMnager.</summary>
    public static GameManager Instance { get; private set; }

    [Header("Configuración")]
    /// <summary>Defines the total time availables to complete the game.</summary>
    public float tiempoTotal = 20f;

    /// <summary>Defines the number of objects required to win the game.</summary>
    public int objetosNecesarios = 3;

    [Header("UI")]
    /// <summary>Displays the remaining game time.</summary>
    public TMP_Text textoTemporizador;

    /// <summary>Displays the collected objects counter image.</summary>
    public Image imagenContador;

    /// <summary>Array of sprites used to visually represent the number of collected objects.</summary>
    public Sprite[] spritesContador;

    /// <summary>Panel that is showm when the player wins.</summary>
    public GameObject panelYouWin;

    /// <summary>Panel that is shown when the player loses.</summary>
    public GameObject panelGameOver;

    private float tiempoRestante;       // Stores the remaining game time. 
    private int objetosRecolectados;    // Stores the number of objects collected by the player.
    private bool juegoTerminado;        // Indicates whether the game has finished.

    /// <summary>Initializes the GameManager instance.</summary>
    void Awake()
    {
        Instance = this;
    }

    /// <summary>Initializes the game variables and UI elements.</summary>
    void Start()
    {
        tiempoRestante = tiempoTotal;
        objetosRecolectados = 0;
        juegoTerminado = false;
        panelYouWin.SetActive(false);
        panelGameOver.SetActive(false);
        ActualizarUI();
    }

    /// <summary>Updates the timer every frame and triggers Game Over win time reaches zero.</summary>
    void Update()
    {
        if (juegoTerminado) return;

        tiempoRestante -= Time.deltaTime;

        if (tiempoRestante <= 0f)
        {
            tiempoRestante = 0f;
            ActualizarUI();
            GameOver();
            return;
        }
        ActualizarUI();
    }

    /// <summary>Called when the player collects and object. Increments the counter and checks for win condition.</summary>
    public void ObjetoRecolectado()
    {
        if (juegoTerminado) return;

        objetosRecolectados++;
        ActualizarUI();

        if (objetosRecolectados >= objetosNecesarios)
            YouWin();
    }

    /// <summary>Updates the timer text and the collected objects counter image.</summary>
    void ActualizarUI()
    {
        textoTemporizador.text = "Tiempo: " + Mathf.CeilToInt(tiempoRestante);
        int i = Mathf.Clamp(objetosRecolectados, 0, spritesContador.Length - 1);
        imagenContador.sprite = spritesContador[i];
    }

    /// <summary>Handles the win condiction: stops the game and shows the victory panel.</summary>
    void YouWin()
    {
        juegoTerminado = true;
        panelYouWin.SetActive(true);
    }

    /// <summary>Handles the lose  condiction: stops the game and shows the game over panel.</summary>
    void GameOver()
    {
        juegoTerminado = true;
        panelGameOver.SetActive(true);
    }
}