using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// To give the shelf the information that the book has been placed.
/// </summary>
public class ShelfManager : MonoBehaviour
{
    [FormerlySerializedAs("shelfDoor")]
    [SerializeField] private ShelfDoor _shelfDoor;
    
    public void DoThings()
    {
        _shelfDoor._bookPlaced = true;
    }
}
