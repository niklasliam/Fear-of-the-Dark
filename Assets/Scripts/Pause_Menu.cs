
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

/// <summary>
/// Is responsible for the ingame pause menu.
/// </summary>
public class PauseMenu : MonoBehaviour
{
    private const string MainMenu = "MainMenu";

    [FormerlySerializedAs("pauseMenuPanel")]
    [SerializeField] private GameObject _pauseMenuPanel;
    [FormerlySerializedAs("optionsMenuPanel")]
    [SerializeField] private GameObject _optionsMenuPanel;
    [FormerlySerializedAs("checkExitPanel")]
    [SerializeField] private GameObject _checkExitPanel;
    [FormerlySerializedAs("checkMainMenuPanel")]
    [SerializeField] private GameObject _checkMainMenuPanel;
    [FormerlySerializedAs("controlPanel")]
    [SerializeField] private GameObject _controlPanel;
    [FormerlySerializedAs("volumePanel")]
    [SerializeField] private GameObject _volumePanel;
    [FormerlySerializedAs("selectButtonPause")]
    [SerializeField] private Button _selectButtonPause;
    [FormerlySerializedAs("selectButtonOption")]
    [SerializeField] private Button _selectButtonOption;
    [FormerlySerializedAs("selectButtoncontrol")]
    [SerializeField] private Button _selectButtoncontrol;
    [FormerlySerializedAs("selectButtonVolume")]
    [SerializeField] private Button _selectButtonVolume;
    [FormerlySerializedAs("selectButtonCheckExit")]
    [SerializeField] private Button _selectButtonCheckExit;
    [FormerlySerializedAs("selectButtonCheckMainMenu")]
    [SerializeField] private Button _selectButtonCheckMainMenu;

    private bool _isPaused = false;

    Player_Controls menu;

    [FormerlySerializedAs("NoteCanvas")]
    [SerializeField] private GameObject _noteCanvas;
    [FormerlySerializedAs("pauseCanvas")]
    [SerializeField] private GameObject _pauseCanvas;

    void OnEnable()
    {
        //Will initialize the input system for the Menu
        menu = new();
        menu.Enable();
        menu.Player.Menu.performed += Menu;
    }

    void OnDisable()
    {
        //Will deactivate the input system for the Menu
        menu.Player.Menu.performed -= Menu;
        menu.Disable();
    }

    void Menu(InputAction.CallbackContext _context)
    {
        ManageMenu();
    }

    public void ManageMenu()
    {
        if (_optionsMenuPanel.activeSelf || _checkExitPanel.activeSelf || _checkMainMenuPanel.activeSelf || _controlPanel.activeSelf || _volumePanel.activeSelf)
        {
            Cursor.visible = true;
            ReturnToPauseMenu();
        }
        else if (_isPaused)
        {
            Cursor.visible = false;
            ResumeGame();
        }
        else
        {
            Cursor.visible = true;
            PauseGame();
        }
    }

    /// <summary>
    /// Will resume back to the game.
    /// </summary>
    public void ResumeGame()
    {
        Time.timeScale = 1f;
        _pauseMenuPanel.SetActive(false);
        _isPaused = false;
        Cursor.visible = false;
        menu.Player.Interact.Enable();
        _pauseCanvas.SetActive(false);
        AudioListener.pause = false;
    }

    /// <summary>
    /// Will activate the pause menu.
    /// </summary>
    public void PauseGame()
    {
        AudioListener.pause = true;
        _pauseCanvas.SetActive(true);
        _pauseMenuPanel.SetActive(true);
        _selectButtonPause.Select();

        //freeze time
        Time.timeScale = 0f;
        _isPaused = true;
        menu.Player.Interact.Disable();
    }

    /// <summary>
    /// Will load the main menu.
    /// </summary>
    public void LoadMainMenu()
    {
        //Unfreeze time
        Time.timeScale = 1f;
        SceneManager.LoadScene(MainMenu);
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

    /// <summary>
    /// Will deactivate the pause menu and activate the options menu. 
    /// </summary>
    public void OpenOptions()
    {
        _pauseMenuPanel.SetActive(false);
        _optionsMenuPanel.SetActive(true);
        _selectButtonOption.Select();
    }

    public void OpenControl()
    {
        _optionsMenuPanel.SetActive(false);
        _controlPanel.SetActive(true);
        _selectButtoncontrol.Select();
    }

    public void VolumeOptions()
    {
        _optionsMenuPanel.SetActive(false);
        _volumePanel.SetActive(true);
        _selectButtonVolume.Select();
    }

    /// <summary>
    /// Will deactivate the options menu and activate the pause menu. 
    /// </summary>
    public void ReturnToPauseMenu()
    {
        _checkExitPanel.SetActive(false);
        _checkMainMenuPanel.SetActive(false);
        _optionsMenuPanel.SetActive(false);
        _controlPanel.SetActive(false);
        _volumePanel.SetActive(false);
        _pauseMenuPanel.SetActive(true);
        _selectButtonPause.Select();
    }

    /// <summary>
    /// Will check if the player really wants to exit the game
    /// </summary>
    public void CheckExit()
    {
        _pauseMenuPanel.SetActive(false);
        _checkExitPanel.SetActive(true);
        _selectButtonCheckExit.Select();
    }

    /// <summary>
    /// Will check if the player really wants to return to main menu
    /// </summary>
    public void CheckMainMenu()
    {
        _pauseMenuPanel.SetActive(false);
        _checkMainMenuPanel.SetActive(true);
        _selectButtonCheckMainMenu.Select();
    }
}

