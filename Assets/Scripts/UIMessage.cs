using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.Serialization;

/// <summary>
/// This script is responsible for showing the player,
/// wich key items have been picked up by him.
/// </summary>
public class UIMessage : MonoBehaviour
{
    [FormerlySerializedAs("pickupText")]
    [SerializeField] private TMP_Text _pickupText;
    [FormerlySerializedAs("displayDuration")]
    [SerializeField] private float _displayDuration = 2f;

    private Coroutine _coroutine;

    void OnEnable()
    {
        Key.OnKeyPickedUp += ShowPickupText;
    }

    void OnDisable()
    {
        Key.OnKeyPickedUp -= ShowPickupText;
    }

    /// <summary>
    /// The text to be shown
    /// </summary>
    /// <param name="_keyID">The ID is, what is being displayed.</param>
    private void ShowPickupText(string _keyID)
    {
        if (_coroutine != null) StopCoroutine(_coroutine);
        _coroutine = StartCoroutine(Display($"Collected {_keyID}"));
    }

    /// <summary>
    /// To show the text for a certain duration of time
    /// </summary>
    /// <param name="_message">The message that is shown</param>
    /// <returns></returns>
    private IEnumerator Display(string _message)
    {
        _pickupText.text = _message;
        _pickupText.gameObject.SetActive(true);

        yield return new WaitForSeconds(_displayDuration);

        _pickupText.gameObject.SetActive(false);
    }
}
