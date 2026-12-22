
using UnityEngine;
using System.Collections;
using UnityEngine.Serialization;

/// <summary>
/// This script was already in the Asset Pack Horror_Mansion,
/// but written in a foreign language. I used the help of Perplexity AI to decipher it
/// and adjust the script a bit more to my needs!!! 
/// </summary>
public class Door : MonoBehaviour, IInteractable
{
    [FormerlySerializedAs("speed")]
    [SerializeField] private float _speed = 2f;

    [FormerlySerializedAs("angle")]
    [SerializeField] private float _angle = 90f;

    [FormerlySerializedAs("isOpen")]
    [SerializeField] private bool _isOpen = false;

    [FormerlySerializedAs("inMotion")]
    [SerializeField] private bool _inMotion = false;

    [FormerlySerializedAs("requiresKey")]
    [SerializeField] private bool _requiresKey = false;

    [FormerlySerializedAs("hasKey")]
    [SerializeField] private bool _hasKey = false;

    [FormerlySerializedAs("requiredKeyID")]
    [SerializeField] private string _requiredKeyID;

    [FormerlySerializedAs("soundWasPlayed")]
    [SerializeField] private bool _soundWasPlayed = false;

    private Quaternion _closedRotation;
    private Quaternion _openRotation;

    [FormerlySerializedAs("audioSourceLock")]
    [SerializeField] private AudioSource _audioSourceLock;

    [FormerlySerializedAs("audioSourceMove")]
    [SerializeField] private AudioSource _audioSourceMove;

    [FormerlySerializedAs("lockedSound")]
    [SerializeField] private AudioClip _lockedSound;

    [FormerlySerializedAs("unlockedSound")]
    [SerializeField] private AudioClip _unlockedSound;

    [FormerlySerializedAs("moveSound")]
    [SerializeField] private AudioClip _moveSound;

    public void Interacting()
    {
        //Check if Key was used and if not aquired, play locked sound
        if (_requiresKey && !_hasKey)
        {
            if (_lockedSound != null && _audioSourceLock != null)
            {
                _audioSourceLock.clip = _lockedSound;
                _audioSourceLock.Play();
            }
            return;
        }

        //Play unlock sound if key was aquired and not played already
        if (_requiresKey && !_soundWasPlayed)
        {
            if (_unlockedSound != null && _audioSourceLock != null)
            {
                _audioSourceLock.clip = _unlockedSound;
                _audioSourceLock.Play();
            }
            _soundWasPlayed = true;
        }

        OpenDoor();
    }

    /// <summary>
    /// The logic for opening the doors.
    /// </summary>
    private void OpenDoor()
    {
        //Only works if door isn't already moving
        if (!_inMotion)
        {
            //Sound for door movement
            if (_moveSound != null && _audioSourceMove != null)
            {
                _audioSourceMove.clip = _moveSound;
                _audioSourceMove.Play();
            }
            _soundWasPlayed = true;
            
            //Direction from the player to the door as vector
            Vector3 _playerDirection = (transform.position - Camera.main.transform.position).normalized;

            //The angle between the direction from the door to the player
            float _angleToPlayer = Vector3.Angle(transform.forward, _playerDirection);

            //When the player stands in front of the door
            if (_angleToPlayer < 90f)
            {
                //To check where the player is standing to the door (left or right)
                if (Vector3.Dot(transform.right, _playerDirection) > 0)
                {
                    //When the player stands to the right
                    _openRotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.y + _angle, transform.eulerAngles.z);
                }
                else
                {
                    //When the player stands to the left
                    _openRotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.y - _angle, transform.eulerAngles.z);
                }
            }
            else
            {
                //When the player stands behind the door
                _openRotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.y - _angle, transform.eulerAngles.z);
            }

            //Start animation for door movement 
            StartCoroutine(ToggleDoor());
        }
    }

    IEnumerator ToggleDoor()
    {
        _inMotion = true;  

        Quaternion _startRotation = transform.rotation;
        Quaternion _targetRotation;

        //Either open or close 
        if (_isOpen)
        {
            _targetRotation = _closedRotation;
        }
        else
        {
            _targetRotation = _openRotation;
        }

        float _timeElapsed = 0f;

        //Lenght of movement
        while (_timeElapsed < _speed)
        {
            //Interpolate rotation in between starting and destination rotation
            transform.rotation = Quaternion.Slerp(_startRotation, _targetRotation, _timeElapsed / _speed);
            //Add time since last frame
            _timeElapsed += Time.deltaTime;
            //Waiting for next frame
            yield return null;
        }

        //Ensuring that the final rotation is the target rotation
        transform.rotation = _targetRotation;
        _isOpen = !_isOpen;
        _inMotion = false; // Tür kann erneut bewegt werden
    }

    /// <summary>
    /// Door starts closed.
    /// </summary>
    void Start()
    {
        _closedRotation = transform.rotation;
    }

    /// <summary>
    /// Event logic, when a puppet or key 
    /// was interacted with, initialize CheckKey.
    /// </summary>
    void OnEnable()
    {
        Puppet.OnPuppetPickedUp += CheckKey;
        Key.OnKeyPickedUp += CheckKey;
    }

    /// <summary>
    /// Event logic, for when object is deactivated.
    /// </summary>
    void OnDisable()
    {
        Puppet.OnPuppetPickedUp -= CheckKey;
        Key.OnKeyPickedUp -= CheckKey;
    }

    /// <summary>
    /// To ensure that the collected key
    /// is the needed one.
    /// </summary>
    /// <param name="_keyID">Common name for key and door</param>
    void CheckKey(string _keyID)
    {
        if (_keyID == _requiredKeyID)
        {
            _hasKey = true;
        }
    }

    /// <summary>
    /// To take key away from player again
    /// </summary>
    public void ResetKeyAccess()
    {
        _hasKey = false;
    }
}