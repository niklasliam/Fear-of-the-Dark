
using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(Rigidbody))]

/// <summary>
///This class is responsible for the sound that is being played, 
///while the player pushes the shelf in the basement.
/// </summary> 
public class PushObjects : MonoBehaviour
{
    private const string Player = "Player";

    [FormerlySerializedAs("audioSource")]
    [SerializeField] private AudioSource _audioSource;
    private Rigidbody _rb;
    private bool _wasMoving = false;
    private bool _isPlayerPushing = false;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        //The desks needs to be pushed with at least over 0.1f to make a sound
        bool _isMoving = _rb.linearVelocity.magnitude > 0.05f;

        if (_isMoving && _isPlayerPushing)
        {
            if (!_audioSource.isPlaying)
            {
                _audioSource.Play();
            }
        }
        else
        {
            if (_audioSource.isPlaying)
            {
                _audioSource.Stop();
            }
        }

        //To save the current movement state and check for the next frame
        _wasMoving = _isMoving;
    }

    /// <summary>
    /// To set the bool true if the player is touching the desk.
    /// </summary>
    /// <param name="_collision">the information for the collision</param>
    private void OnCollisionEnter(Collision _collision)
    {
        if (_collision.gameObject.CompareTag(Player))
        {
            _isPlayerPushing = true;
        }
    }

    /// <summary>
    /// To set the bool false if the player isn't touching the desk anymore.
    /// </summary>
    /// <param name="_collision">the information for the collision</param>
    private void OnCollisionExit(Collision _collision)
    {
        if (_collision.gameObject.CompareTag(Player))
        {
            _isPlayerPushing = false;
        }
    }

    void PlayAudio()
    {
        //Only play if it isn't already playing
        if (!_audioSource.isPlaying)
        {
            _audioSource.Play();
        }
    }
}
