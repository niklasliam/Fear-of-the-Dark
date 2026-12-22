using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// A manager for the key items of the final forest part.
/// </summary>
public class KeyItemManager : MonoBehaviour
{
    [FormerlySerializedAs("itemCount")]
    [SerializeField] private int _itemCount = 0;
    [FormerlySerializedAs("keyIDToUnlockDoor")]
    [SerializeField] private string _keyIDToUnlockDoor;
    [FormerlySerializedAs("ui")]
    [SerializeField] private KeyItemUI _keyItemUI;

    private const int Max = 6;
    private const string KeyID = "Exit";

    /// <summary>
    /// Will be triggered after a key item was picked up.
    /// The item count will go up and so will the matching UI.
    /// </summary>
    public void CountUp()
    {
        _itemCount++;
        _keyItemUI.ShowItemMessage();
        _keyItemUI.ShowCountMessage(_itemCount, Max);
        //When all items were collected, the gates can be opened
        if (_itemCount == Max)
        {
            TriggerKeyEvent();
        }
    }

    /// <summary>
    /// To be able to access the ID,
    /// to unlock the gate with the same code.
    /// </summary>
    private void TriggerKeyEvent()
    {
        Key.ExitItemsPickup(KeyID);
    }
}
