using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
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

    public void AddScore(int amount)
    {
        score += amount;
        scoreText.text = "Puntaje: " + score;
    }

    public void SumarVida(int cantidad)
    {
        vidas = Mathf.Min(vidas + cantidad, vidasMax);
        ActualizarVidas();
    }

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

    public void GameOver()
    {
        Time.timeScale = 0f; // pausa el juego
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
