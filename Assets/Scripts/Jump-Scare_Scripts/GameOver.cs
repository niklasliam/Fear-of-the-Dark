using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

/// <summary>
/// Logic for when the player goes game over.
/// </summary>
public class GameOver : MonoBehaviour
{
    private const string Main = "MainMenu";
    private const string Game = "Game";
    [FormerlySerializedAs("gameOverCanvas")]
    [SerializeField] private GameObject _gameOverCanvas;
    [FormerlySerializedAs("gameOverPanel")]
    [SerializeField] private GameObject _gameOverPanel;
    [SerializeField] private Button _selectButton;
    void Start()
    {
        _gameOverPanel.SetActive(false);
        Cursor.visible = false;
    }

    public void InitiateGameOver()
    {
        _gameOverCanvas.SetActive(true);
        _gameOverPanel.SetActive(true);
        Cursor.visible = true;
        _selectButton.Select();
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(Main); 
    }

    public void ReloadScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(Game);
    }
}
