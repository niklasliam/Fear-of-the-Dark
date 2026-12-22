
using UnityEngine;
using System.Collections;
using UnityEngine.Serialization;

/// <summary>
/// The logic for the door and gate that are 
/// closed behind the player, to lock him up.
/// </summary>
public class LockDoor : MonoBehaviour
{
    [FormerlySerializedAs("xRotation")]
    [SerializeField] private float _xRotation;
    [FormerlySerializedAs("yRotation")]
    [SerializeField] private float _yRotation;
    [FormerlySerializedAs("zRotation")]
    [SerializeField] private float _zRotation;

    [FormerlySerializedAs("audioSource")]
    [SerializeField] private AudioSource _audioSource;
    [FormerlySerializedAs("slamSound")]
    [SerializeField] private AudioClip _slamSound;
    [FormerlySerializedAs("lockSound")]
    [SerializeField] private AudioClip _lockSound;
    [FormerlySerializedAs("waitingTime")]
    [SerializeField] private float _waitingTime = 2f;

    /// <summary>
    /// The position of the Door/Gate 
    /// will be reset to the default position.
    /// </summary>
    public void ResetPosition()
    {
        transform.rotation = Quaternion.Euler(_xRotation, _yRotation, _zRotation);

        if (_audioSource != null && _slamSound != null && _lockSound != null)
        {
            StartCoroutine(PlaySoundsInSequence());
        }
    }

    /// <summary>
    /// Two sounds will be played, the first for the slam 
    /// and the second with a delay as a locking sound.
    /// </summary>
    /// <returns></returns>
    private IEnumerator PlaySoundsInSequence()
    {
        //Slam sound
        _audioSource.clip = _slamSound;
        _audioSource.Play();

        //Wait for finsihing slam sound
        yield return new WaitForSeconds(_waitingTime);

        //Locking Door sound
        _audioSource.clip = _lockSound;
        _audioSource.Play();
    }
}
