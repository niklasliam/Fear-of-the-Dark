using System;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// The logic for when the player picks up the flashlight.
/// </summary>
public class Flashlight : MonoBehaviour, IInteractable
{
    public static event Action OnFlashlightPickedUp;
    [FormerlySerializedAs("audioSource")]
    [SerializeField] private AudioSource _audioSource;
    [FormerlySerializedAs("pickupSound")]
    [SerializeField] private AudioClip _pickupSound;

    public void Interacting()
    {
        PickUpFlashlight();
    }

    /// <summary>
    /// When picking up the flashlight object.
    /// </summary>
    void PickUpFlashlight()
    {
        //The sound
        if (_pickupSound != null && _audioSource != null)
        {
            _audioSource.clip = _pickupSound;
            _audioSource.Play();
        }
        //Will initiate the event so the flashlight can be used after pick up
        OnFlashlightPickedUp?.Invoke();
        Destroy(gameObject);
    }
}
