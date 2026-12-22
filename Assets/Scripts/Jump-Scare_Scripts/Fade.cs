using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.Serialization;

/// <summary>
/// This script is responsible for the fadeing effect of the jumpscares.
/// </summary>
public class Fade : MonoBehaviour
{
    [FormerlySerializedAs("fadingImage")]
    [SerializeField] private Image _fadingImage;
    [FormerlySerializedAs("fadeDuration")]
    [SerializeField] private float _fadeDuration = 2f;

    /// <summary>
    /// The coroutine that initiates the fading effect after the jumpscare.
    /// </summary>
    /// <param name="_delay">The times value for the delay</param>
    /// <returns></returns>
    public IEnumerator Fading(float _delay)
    {
        float _time = 0;
        yield return new WaitForSeconds(_delay);

        Color _startingColor = _fadingImage.color;
        Color _endingColor = new Color(0, 0, 0, 1f);

        while (_time < _fadeDuration)
        {
            _time += Time.deltaTime;
            _fadingImage.color = Color.Lerp(_startingColor, _endingColor, _time / _fadeDuration);
            yield return null;
        }
        _fadingImage.color = _endingColor;
    }
}
