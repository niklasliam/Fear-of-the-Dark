using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.Serialization;

/// <summary>
/// The logic for the Key Item UI that are displayed to the player.
/// </summary>
public class KeyItemUI : MonoBehaviour
{
    private const string ItemMessage = "Collected Artefact";

    [FormerlySerializedAs("countText")]
    [SerializeField] private TMP_Text _countText;
    [FormerlySerializedAs("itemText")]
    [SerializeField] private TMP_Text _itemText;
    [FormerlySerializedAs("displayDuration")]
    [SerializeField] private float _displayDuration = 2f;

    private Coroutine _coroutine;

    /// <summary>
    /// Shows the player how many of the 6 key items are collected.
    /// </summary>
    /// <param name="_current">current number of items</param>
    /// <param name="_max">max amount of items</param>
    public void ShowCountMessage(int _current, int _max)
    {
        string _countMessage = ($"{_current}/{_max}");
        _countText.text = _countMessage;
        _countText.gameObject.SetActive(true);
    }

    /// <summary>
    /// Shows a short message after the player collected an item.
    /// </summary>
    public void ShowItemMessage()
    {
        if (_coroutine != null)StopCoroutine(_coroutine);
        _coroutine = StartCoroutine(Display(ItemMessage));
    }

    /// <summary>
    /// A coroutine to show the message for a certain duration.
    /// </summary>
    /// <param name="_itemMessage">The message to be shown</param>
    /// <returns></returns>
    private IEnumerator Display(string _itemMessage)
    {
        _itemText.text = _itemMessage;
        _itemText.gameObject.SetActive(true);

        yield return new WaitForSeconds(_displayDuration);

        _itemText.gameObject.SetActive(false);
    }
}
