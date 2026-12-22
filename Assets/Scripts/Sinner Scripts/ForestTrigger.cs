
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// This script is repsonsible for closing the gate behind
/// the player after he overtsepped the trigger
/// and will then initiate the active phases of the Sinner,
/// beginning with the investiagte state.
/// </summary>
public class ForestTrigger : MonoBehaviour
{
    private const string Tag = "Player";
    private const string Closed = "Gate closed";
    private const string Reset = "Reset Gate";

    [FormerlySerializedAs("gateLeft")]
    [SerializeField] private Door _gateLeft;
    [FormerlySerializedAs("gateRight")]
    [SerializeField] private Door _gateRight;
    [FormerlySerializedAs("lockGateLeft")]
    [SerializeField] private LockDoor _lockGateLeft;
    [FormerlySerializedAs("lockGateRight")]
    [SerializeField] private LockDoor _lockGateRight;
    [SerializeField] private FSM changeState;

    /// <summary>
    /// Initiate the whole process when the player steps on the detection trigger.
    /// </summary>
    private void OnTriggerEnter(Collider _other)
    {
        if (_other.CompareTag(Tag))
        {
            if (_gateLeft != null && _gateRight != null)
            {
                //Player loses the access to both gates
                _gateLeft.ResetKeyAccess();
                _gateRight.ResetKeyAccess();
                Debug.Log(Closed);

                //The position of the gate will be reset aswell
                if (_lockGateLeft != null && _lockGateRight)
                {
                    _lockGateLeft.ResetPosition();
                    _lockGateRight.ResetPosition();
                    Debug.Log(Reset);
                    Destroy(gameObject);

                    //Start investigate state
                    if (changeState != null)
                    {
                        changeState.ChangeState(changeState.InvestigateState);
                    }
                }
            }
        }
    }
}
