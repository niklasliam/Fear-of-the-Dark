using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

/// <summary>
/// The logic so player can use the flashlight
/// by pressing 'F' after pick up.
/// </summary>
public class FlashlightController : MonoBehaviour
{
    [FormerlySerializedAs("hasFlashlight")]
    [SerializeField] private bool _hasFlashlight = false;

    [FormerlySerializedAs("flashlight")]
    [SerializeField] private Light _flashlight;

    [FormerlySerializedAs("isActive")]
    [SerializeField] private bool _isActive = false;

    [FormerlySerializedAs("flashlightHitBox")]
    [SerializeField] private GameObject _flashlightHitBox;

    Player_Controls inputFlash = null;

    [FormerlySerializedAs("audioSource")]
    [SerializeField] private AudioSource _audioSource;
    [FormerlySerializedAs("pickupSound")]
    [SerializeField] private AudioClip _pickupSound;

    void OnEnable()
    {
        //Event to ensure that the flashlight has been picked up
        Flashlight.OnFlashlightPickedUp += EnableFlashlight;

        inputFlash = new();
        inputFlash.Enable();
        inputFlash.Player.Flash.performed += Flashing;
        _flashlightHitBox.SetActive(false);
    }

    void OnDisable()
    {
        Flashlight.OnFlashlightPickedUp -= EnableFlashlight;
        inputFlash.Player.Flash.performed -= Flashing;
        inputFlash.Disable();
    }

    /// <summary>
    /// When the flashlight is turned on.
    /// </summary>
    public void EnableFlashlight()
    {
        _hasFlashlight = true;
        //Hitbox for flashlight ray to stun sinner
        _flashlightHitBox.SetActive(false);
    }

    /// <summary>
    /// When the flashlight usage key is used.
    /// </summary>
    /// <param name="_context"></param>
    void Flashing(InputAction.CallbackContext _context)
    {
        //Only works when the flashlight was collected
        if (_hasFlashlight)
        {
            //Play click sound
            if (_pickupSound != null && _audioSource != null)
            {
                _audioSource.clip = _pickupSound;
                _audioSource.Play();
            }
            //To switch current state of flashlight
            _isActive = !_isActive;

            //Flash light will turn on/off
            _flashlight.enabled = _isActive;
            _flashlightHitBox.SetActive(_isActive);
        }
    }
}
