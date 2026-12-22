using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// The logic for the light switches inside of the mansion.
/// </summary>
public class LightSwitches : MonoBehaviour, IInteractable
{
    [FormerlySerializedAs("lightSourceOne")]
    [SerializeField] private Light _lightSourceOne;
    [FormerlySerializedAs("lightSourceTwo")]
    [SerializeField] private Light _lightSourceTwo;
    [FormerlySerializedAs("isActive")]
    [SerializeField] private bool _isActive = false;
    [FormerlySerializedAs("audioSource")]
    [SerializeField] private AudioSource _audioSource;
    [FormerlySerializedAs("interactingSound")]
    [SerializeField] private AudioClip _interactingSound;

    public void Interacting()
    {
        ManageSwitch();
    }

    /// <summary>
    /// When the player interacts with a light switch, 
    /// it will change it's state accordingly, on/off.
    /// </summary>
    private void ManageSwitch()
    {
        _isActive = !_isActive;
        if (_interactingSound != null && _audioSource != null)
        {
            _audioSource.clip = _interactingSound;
            _audioSource.Play();
        }
        if (_lightSourceOne != null) _lightSourceOne.enabled = _isActive;
        if (_lightSourceTwo != null) _lightSourceTwo.enabled = _isActive;
    }
}
