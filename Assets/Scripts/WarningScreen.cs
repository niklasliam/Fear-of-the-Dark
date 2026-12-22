using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

/// <summary>
/// The warning screen that is shown 
/// at the start of the game.
/// </summary>
public class WarningScreenManager : MonoBehaviour
{
    [FormerlySerializedAs("warningCanvas")]
    [SerializeField] private GameObject _warningCanvas;
    [FormerlySerializedAs("warningImage")]
    [SerializeField] private Image _warningImage;
    [FormerlySerializedAs("displayDuration")]
    [SerializeField] private float _displayDuration = 7f;
    [FormerlySerializedAs("fadeDuration")]
    [SerializeField] private float _fadeDuration = 2f;
    [FormerlySerializedAs("pauseMenu")]
    [SerializeField] private GameObject _pauseMenu;
    [SerializeField] private TMP_Text _warningText1;
    [SerializeField] private TMP_Text _warningText2;
    [SerializeField] private TMP_Text _warningText3;
    [SerializeField] private Image _extraImage;

    private void Start()
    {
        if (_warningCanvas != null)
        {
            //So the menu can't be accessed yet
            _pauseMenu.SetActive(false);
            _warningCanvas.SetActive(true);
            StartCoroutine(ShowAndFadeWarning());
        }
    }

    /// <summary>
    /// A coroutine to show the warning screen for a certain duration of time.
    /// </summary>
    /// <returns></returns>
    private IEnumerator ShowAndFadeWarning()
    {
        Time.timeScale = 0f;

        //Wait for a real amount of time due to timeScale being disabled
        yield return new WaitForSecondsRealtime(_displayDuration);

        float _timer = 0f;
        Color _color = _warningImage.color;
        Color text1Color = _warningText1.color;
        Color text2Color = _warningText2.color;
        Color text3Color = _warningText3.color;
        Color extraImgColor = _extraImage.color;

        //Within a certain time the screen will vanish
        while (_timer < _fadeDuration)
        {
            _timer += Time.unscaledDeltaTime;
            float _alpha = Mathf.Lerp(1f, 0f, _timer / _fadeDuration);
            _warningImage.color = new Color(_color.r, _color.g, _color.b, _alpha);
            _warningText1.color = new Color(text1Color.r, text1Color.g, text1Color.b, _alpha);
            _warningText2.color = new Color(text2Color.r, text2Color.g, text2Color.b, _alpha);
            _warningText3.color = new Color(text3Color.r, text3Color.g, text3Color.b, _alpha);
            _extraImage.color = new Color(extraImgColor.r, extraImgColor.g, extraImgColor.b, _alpha);


            yield return null;
        }

        //Time resumes and pause menu is now accessable
        _warningCanvas.SetActive(false);
        Time.timeScale = 1f;
        _pauseMenu.SetActive(true);
    }
}

