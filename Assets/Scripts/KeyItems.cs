using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// The script for when the player interacts with the key items.
/// </summary>
public class KeyItems : MonoBehaviour, IInteractable
{
    [FormerlySerializedAs("item")]
    [SerializeField] private GameObject _item;
    [FormerlySerializedAs("keyItemManager")]
    [SerializeField] private KeyItemManager _keyItemManager;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _pickUpSound;

    public void Interacting()
    {
        PickUp();
    }

    private void PickUp()
    {
        _keyItemManager.CountUp();

        if (_pickUpSound != null && _audioSource != null)
        {
            _audioSource.clip = _pickUpSound;
            _audioSource.Play();
        }
        GameObject.Destroy(_item);
    }
}
