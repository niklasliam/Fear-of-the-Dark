
using UnityEngine;

/// <summary>
/// The Sinner has a detection sphere that checks, if the player is close enough,
/// to start a chase and if that is not the case, 
/// it will stay in the invastigate state.
/// </summary>
public class DetectionTrigger : MonoBehaviour
{
    private const string Tag = "Player";
    private const string Found = "Found Player";
    private const string Lost = "Player lost";

    private FSM _fsm;
    private bool _isPlayerInRange;
    private void Start()
    {
        _fsm = GetComponentInParent<FSM>();
        _isPlayerInRange = false;
    }

    /// <summary>
    /// When player collides with the detectiom sphere, the Sinner
    /// will initiate the chase state.
    /// </summary>
    private void OnTriggerEnter(Collider _other)
    {
        if (_other.CompareTag(Tag))
        {
            Debug.Log(Found);

            if (_fsm != null)
            {
                _fsm.ChangeState(_fsm.ChaseState);
            }

            _isPlayerInRange = true;
        }
    }

    /// <summary>
    /// When player leaves the detectiom sphere, the Sinner
    /// will initiate the invastigate state again.
    /// </summary>
    private void OnTriggerExit(Collider _other)
    {
        if (_other.CompareTag(Tag))
        {
            Debug.Log(Lost);

            if (_fsm != null)
            {
                _fsm.ChangeState(_fsm.InvestigateState);
            }

            _isPlayerInRange = false;
        }
    }

    /// <summary>
    /// To be able to check if Player should be chased.
    /// </summary>
    /// <returns></returns>
    public bool IsPlayerInRange()
    {
        return _isPlayerInRange;
    }
}
