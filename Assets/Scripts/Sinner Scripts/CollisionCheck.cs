using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// This makes the detection trigger check, if the player
/// was caught by the Sinner (touched), a jumpscare will play
/// and initiate game over.
/// </summary>
public class CollisionCheck : MonoBehaviour
{
    private const string Tag = "Player";
    [FormerlySerializedAs("jumpScareManager")]
    [SerializeField] private JumpScareManager _jumpScareManager;

    private void OnTriggerEnter(Collider _other)
    {
        if (_other.gameObject.CompareTag(Tag))
        {
            _jumpScareManager.TriggerSinner();
        }
    }
}
