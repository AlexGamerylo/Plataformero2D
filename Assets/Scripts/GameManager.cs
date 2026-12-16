using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>Lleva el puntaje, las vidas y el Game Over. Hay uno por escena.</summary>
public class GameManager : MonoBehaviour
{
    /// <summary>Acceso directo para que monedas, corazones y obstáculos avisen sin buscarlo.</summary>
    public static GameManager Instance;

    public GameObject gameOverPanel;
    public TextMeshProUGUI scoreText;

    private int score = 0;

    public int vidasMax = 3;
    public int vidas = 3;
    public TextMeshProUGUI vidasText;

    void Awake()
    {
        Instance = this;
        vidas = vidasMax;
    }

    void Start()
    {
        if (scoreText != null)
            scoreText.text = "Puntaje: " + score;
        ActualizarVidas();
    }

    /// <summary>Suma puntos y actualiza el texto del puntaje.</summary>
    public void AddScore(int amount)
    {
        score += amount;
        scoreText.text = "Puntaje: " + score;
    }

    /// <summary>Suma vidas sin pasar de vidasMax.</summary>
    public void SumarVida(int cantidad)
    {
        vidas = Mathf.Min(vidas + cantidad, vidasMax);
        ActualizarVidas();
    }

    /// <summary>Resta vidas y termina el juego al llegar a 0.</summary>
    public void PerderVida(int cantidad)
    {
        vidas -= cantidad;
        ActualizarVidas();
        if (vidas <= 0)
            GameOver();
    }

    void ActualizarVidas()
    {
        if (vidasText != null)
            vidasText.text = "Vidas: " + Mathf.Max(vidas, 0);
    }

    /// <summary>Muestra el panel de Game Over y congela el juego.</summary>
    public void GameOver()
    {
        Time.timeScale = 0f; // detiene física y animaciones mientras el panel está abierto
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    /// <summary>Recarga el nivel. Lo llama el botón del panel de Game Over.</summary>
    public void RestartGame()
    {
        Time.timeScale = 1f; // GameOver lo dejó en 0 y la escena nueva lo heredaría
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
