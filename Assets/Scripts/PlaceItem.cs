using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// The logic for the Items that can be picked up and
/// then placed on a specific place by the player.
/// </summary>
public class PlaceItem : MonoBehaviour, IInteractable
{
    [Header("Default Settings")]
    [FormerlySerializedAs("hasKeyItem")]
    [SerializeField] private bool _hasKeyItem = false;
    [FormerlySerializedAs("requiredKeyItemID")]
    [SerializeField] private string _requiredKeyItemID;
    [FormerlySerializedAs("hasBeenPlaced")]
    [SerializeField] private bool _hasBeenPlaced = false;

    [Header("Destroy Object")]
    [SerializeField] private bool _destroyObjectOne = false;
    [SerializeField] private GameObject _objectToDestroyOne;
    [SerializeField] private bool _destroyObjectTwo = false;
    [SerializeField] private GameObject _objectToDestroyTwo;

    [Header("Shelf Key Item")]
    [FormerlySerializedAs("isShelfItem")]
    [SerializeField] private bool _isShelfItem = false;
    [FormerlySerializedAs("shelfManager")]
    [SerializeField] private ShelfManager _shelfManager;

    [Header("Sound")]
    [FormerlySerializedAs("audioSource")]
    [SerializeField] private AudioSource _audioSource;
    [FormerlySerializedAs("placeSound")]
    [SerializeField] private AudioClip _placeSound;

    public void Interacting()
    {
       //Doesn't work when the player doesn't have the key item or when it has already been placed
        if (!_hasKeyItem && !_hasBeenPlaced)
        {
            return;
        }

        PlacingItem();

        //Inform the shelf manger if it's a shelf item
        if (_isShelfItem && _shelfManager != null)
        {
            _shelfManager.DoThings();
        }
    }

    /// <summary>
    /// For placing the item in a ceratin spot.
    /// </summary>
    private void PlacingItem()
    {
        //Play sound
        if (_placeSound != null && _audioSource != null)
        {
            _audioSource.clip = _placeSound;
            _audioSource.Play();
        }

        //Make the "placed" item visible
        GetComponentInChildren<MeshRenderer>().enabled = true;
        _hasBeenPlaced = true;
        if (_destroyObjectOne)
        {
            Destroy(_objectToDestroyOne);
        }
        if (_destroyObjectTwo)
        {
            Destroy(_objectToDestroyTwo);
        }
    }

    private void OnEnable()
    {
        Key.OnKeyPickedUp += CheckKey;
    }
    void OnDisable()
    {
        Key.OnKeyPickedUp -= CheckKey;
    }

    void CheckKey(string _keyID)
    {
        if (_keyID == _requiredKeyItemID)
        {
            _hasKeyItem = true;
        }
    }
}
