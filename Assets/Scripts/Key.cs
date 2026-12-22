using System;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// This script enables the feature to pick up keys and key-items.
/// </summary>
public class Key : MonoBehaviour, IInteractable
{
    public static event Action<string> OnKeyPickedUp;

    [FormerlySerializedAs("keyID")]
    [SerializeField] private string _keyID;
    [FormerlySerializedAs("audioSource")]
    [SerializeField] private AudioSource _audioSource;
    [FormerlySerializedAs("pickupSound")]
    [SerializeField] private AudioClip _pickupSound;

    public void Interacting()
    {
        PickUpKey();
    }

    /// <summary>
    /// When the player picks up the key.
    /// </summary>
    void PickUpKey()
    {
        //Jiggle sound
        if (_pickupSound != null && _audioSource != null)
        {
            _audioSource.clip = _pickupSound;
            _audioSource.Play();
        }

        //Give out the information of the key that's being picked up
        if (OnKeyPickedUp != null)
        {
            OnKeyPickedUp.Invoke(_keyID);
        }

        Destroy(gameObject);
    }

    //To check ID of the specific key with the door script
    public string GetKeyID() => _keyID;

    public static void ExitItemsPickup(string _keyID)
    {
        if (OnKeyPickedUp != null)
        {
            OnKeyPickedUp.Invoke(_keyID);
        }
    }
}
