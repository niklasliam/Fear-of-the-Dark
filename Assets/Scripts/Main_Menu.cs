
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

/// <summary>
/// This class has the logic,
/// for the main menu navigation.
/// </summary>
public class MainMenu : MonoBehaviour
{
    private const string Game = "Game";

    [FormerlySerializedAs("mainMenuPenal")]
    [SerializeField] private GameObject _mainMenuPenal;
    [FormerlySerializedAs("optionsPanel")]
    [SerializeField] private GameObject _optionsPanel;
    [FormerlySerializedAs("selectButtonMainMenu")]
    [SerializeField] private Button _selectButtonMainMenu;
    [FormerlySerializedAs("selectButtonOption")]
    [SerializeField] private Button _selectButtonOption;

    //To show the mouse cursor
    private void Awake()
    {
        Cursor.visible = true;
        _selectButtonMainMenu.Select();
        AudioListener.pause = false;
    }

    /// <summary>
    /// Will make the options menu visible
    /// and the main menu invisible.
    /// </summary>
    public void Options()
    {
        _mainMenuPenal.SetActive(false);
        _optionsPanel.SetActive(true);
        _selectButtonOption.Select();
    }

    /// <summary>
    /// Will make the main menu visible
    /// and the options menu invisible.
    /// </summary>
    public void Return()
    {
        _mainMenuPenal.SetActive(true);
        _optionsPanel.SetActive(false);
        _selectButtonMainMenu.Select();
    }

    /// <summary>
    /// Will load the game.
    /// </summary>
    public void StartGame()
    {
        SceneManager.LoadScene(Game);
        Time.timeScale = 1f;
    }

    /// <summary>
    /// When using the Unity Editor, it will close Playmode.
    /// When using the real application, it will close the program.
    /// </summary>
    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
#else
Application.Quit();
#endif
    }
}

