using UnityEngine;

/// <summary>
/// This script handles the logic of the initiation of the blinded state from the Sinner. 
/// With a flash light the sinner can be blinded for a short period of time.
/// This happens over a invisible hitbox equiped to the flashlight,
/// that stuns the Sinner when he is close enough.
/// </summary>
public class FlashDetection : MonoBehaviour
{
    private const string Tag = "Flashlight";
    private const string Message = "Blinded!";

    [SerializeField] private FSM changeState;
    [SerializeField] private float _flashCooldown = 20f;
    [SerializeField] private float _flashTime;
    [SerializeField] private bool _canBeFlashed = true;

    /// <summary>
    /// Will be called upon when the flashlight hitbox hits the Sinners eye.
    /// </summary>
    private void OnTriggerStay(Collider _other)
    {
        //Sinner can only be stunned by hit and if the stun is not on cooldown
        if (_other.CompareTag(Tag) && _canBeFlashed)
        {
            Debug.Log(Message);

            //Initiate the flashed state
            if (changeState != null)
            {
                changeState.ChangeState(changeState.FlashedState);
            }

            //Stunning is now on a cooldown
            _canBeFlashed = false;
            //Will check the future point in time, when it is possible to stun again.
            _flashTime = Time.time + _flashCooldown;
        }
    }

    /// <summary>
    /// Will check when the future point in time is reached and 
    /// make the Sinner stunnable again.
    /// </summary>
    private void Update()
    {
        if (Time.time >= _flashTime)
        {
            _canBeFlashed = true;
        }
    }
}
