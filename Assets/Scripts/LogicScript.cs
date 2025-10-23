using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LogicScript : MonoBehaviour
{
    public int playerScore;
    public Text scoreText;
    public GameObject gameOverScreen;
    public BirdPlayerScript bird;

    [ContextMenu("Increase Score")]
    public void AddScore(int amount)
    {
        playerScore += amount;
        scoreText.text = playerScore.ToString();
        // Debug.Log("Score: " + playerScore);
    }

    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void gameOver()
    {
        gameOverScreen.SetActive(true);
    }
}
