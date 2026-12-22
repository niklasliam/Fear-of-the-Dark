using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class FlashedState : State
{
    private const string Blind = "You blinded me";
    private const string Chase = "I shall chase";

    private NavMeshAgent _agent;
    private Animator _animator;
    private SinnerAnimations _animationHandler;

    private float _flashDuration = 10f;

    public FlashedState(FSM fsm, SinnerAnimations animationHandler) : base(fsm)
    {
        _animationHandler = animationHandler;
    }

    /// <summary>
    /// Will make the Sinner stop walking and start a coroutine,
    /// wich is responsible for the flash duration.
    /// </summary>
    public override void Enter()
    {
        Debug.Log(Blind);
        //To get the navmeshagent, for navigation
        _agent = _fsm.GetComponent<NavMeshAgent>();
        //Play animation
        _animationHandler.PlayScream();
        //Stop movement
        _agent.speed = 0f;
        //A coroutine for the time the Sinner is stunned for
        _fsm.StartCoroutine(FlashDurationTimer());
    }

    public override State Tick()
    {
        return null;
    }

    /// <summary>
    /// Will wait a fixed time that the Sinner is stunned for after beeing flashed.
    /// When the player leaves the detection radius the Sinner will, no matter the time
    /// return to investigate again, when the player is still near though,
    /// the Sinner will go back to hunting the player.
    /// </summary>
    /// <returns></returns>
    private IEnumerator FlashDurationTimer()
    {
        yield return new WaitForSeconds(_flashDuration);

        //Check if player is in range for chase after stun, otherwise investigate
        if (_fsm.GetComponentInChildren<DetectionTrigger>().IsPlayerInRange())
        {
            Debug.Log(Chase);
            _fsm.ChangeState(_fsm.ChaseState);
        }
    }

    /// <summary>
    /// Stops the stun animation.
    /// </summary>
    public override void Exit()
    {
        _animationHandler.StopScream();
    }
}
