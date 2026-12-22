using UnityEngine;
using System.Collections;
using UnityEngine.Serialization;

/// <summary>
/// For the secret shelf that the player needs
/// to move away in order to progress.
/// </summary>
public class ShelfDoor : MonoBehaviour, IInteractable
{
    [Header("Requirements:")]
    [FormerlySerializedAs("keyCodeWasEntered")]
    [SerializeField] private bool _keyCodeWasEntered = false;
    [FormerlySerializedAs("bookPlaced")]
    [SerializeField] public bool _bookPlaced = false;

    [Header("Shelf:")]
    [FormerlySerializedAs("shelf")]
    [SerializeField] private GameObject _shelf;
    [FormerlySerializedAs("rotationAngle")]
    [SerializeField] private float _rotationAngle = 45f;
    [FormerlySerializedAs("rotationDuration")]
    [SerializeField] private float _rotationDuration = 1f;
    [FormerlySerializedAs("elapsedTime")]
    [SerializeField] private float _elapsedTime = 0;
    [FormerlySerializedAs("shelfIsDone")]
    [SerializeField] private bool _shelfIsDone = false;

    [Header("Sounds:")]
    [FormerlySerializedAs("audioSourceClock")]
    [SerializeField] private AudioSource _audioSourceClock;
    [FormerlySerializedAs("audioSourceShelf")]
    [SerializeField] private AudioSource _audioSourceShelf;
    [FormerlySerializedAs("clockSound")]
    [SerializeField] private AudioClip _clockSound;
    [FormerlySerializedAs("shelfSound")]
    [SerializeField] private AudioClip _shelfSound;

    public void Interacting()
    {
        //Only works when all tasks have been completed and the shelf isn't currently shifting
        if (_keyCodeWasEntered && _bookPlaced && !_shelfIsDone)
        {
            _shelfIsDone = true;
            StartCoroutine(ShelfRotation());
        }
    }

    /// <summary>
    /// When the required Keycode was entered.
    /// </summary>
    public void KeyCodeEntered()
    {
        _keyCodeWasEntered = true;
    }

    /// <summary>
    /// The animation of the shelf that is shifting.
    /// </summary>
    /// <returns></returns>
    private IEnumerator ShelfRotation()
    {
        if (_clockSound != null && _audioSourceClock != null)
        {
            _audioSourceClock.clip = _clockSound;
            _audioSourceClock.Play();
        }

        if (_shelfSound != null && _audioSourceShelf != null)
        {
            _audioSourceShelf.clip = _shelfSound;
            _audioSourceShelf.Play();
        }

        Quaternion _startRotation = _shelf.transform.rotation;
        Quaternion _endRotation = _startRotation * Quaternion.Euler(0, _rotationAngle, 0);

        //To determine the final destination and duration for the shelf
        while (_elapsedTime < _rotationDuration)
        {
            _shelf.transform.rotation = Quaternion.Slerp(_startRotation, _endRotation, _elapsedTime / _rotationDuration);
            _elapsedTime += Time.deltaTime;
            yield return null;
        }
        _shelf.transform.rotation = _endRotation;
    }
}
