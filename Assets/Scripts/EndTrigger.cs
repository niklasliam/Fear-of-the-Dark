using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.Serialization;
using UnityEngine.UI;

/// <summary>
/// The logic for when the player interacts with the eye 
/// and therefore initiates the ending sequence.
/// </summary>
public class EndGame : MonoBehaviour, IInteractable
{
    [FormerlySerializedAs("canvas")]
    [SerializeField] private Canvas _canvas;
    [FormerlySerializedAs("fadeDuration")]
    [SerializeField] private float _fadeDuration = 5f;
    [SerializeField] private Button _selectButton;

    private CanvasGroup canvasGroup;

    private void Start()
    {
        //Hide canvas
        _canvas.gameObject.SetActive(false);

        //Try to access canvas group, if not present, create one  
        canvasGroup = _canvas.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = _canvas.gameObject.AddComponent<CanvasGroup>();
        }

        //Canvas is fully transparent in the beginning
        canvasGroup.alpha = 0f;
    }

    /// <summary>
    /// On interaction with the eye.
    /// </summary>
    public void Interacting()
    {
        Time.timeScale = 0f;
        Cursor.visible = true;
        _canvas.gameObject.SetActive(true);
        //Start fading sequence
        StartCoroutine(FadeInCanvas());
    }

    /// <summary>
    /// The coroutine for the fade in.
    /// </summary>
    /// <returns></returns>
    private IEnumerator FadeInCanvas()
    {
        float _timer = 0f;
        canvasGroup.alpha = 0f;

        //Loop until destined duration was reached
        while (_timer < _fadeDuration)
        {
            //Count time, even though Delta Time is 0
            _timer += Time.unscaledDeltaTime;
            //Adjust alpha value in ratio to elapsed time
            canvasGroup.alpha = Mathf.Clamp01(_timer / _fadeDuration);
            yield return null;
        }
        //Alpha needs to be 1 (visible) in the end
        canvasGroup.alpha = 1f;
        _selectButton.Select();
        AudioListener.pause = true;
    }

    /// <summary>
    /// To load main menu.
    /// </summary>
    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    /// <summary>
    /// To quit the game.
    /// </summary>
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
}