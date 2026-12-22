using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// This is the logic of the chase state frome the Sinner.
/// When the player is within the detection sphere this will trigger 
/// and try to catch the player at his current position.
/// </summary>
public class ChaseState : State
{
    private const string Chase = "Chase initiated";
    private const string Player = "Player";
    private const string Over = "Chase over";

    private Transform _player;
    private NavMeshAgent _agent;
    private Animator _animator;
    private SinnerAnimations _animationHandler;

    public ChaseState(FSM fsm, SinnerAnimations animationHandler) : base(fsm)
    {
        _animationHandler = animationHandler;
    }

    /// <summary>
    /// This will trigger when the Sinner changes into the chase state.
    /// The stats for the chase are set and the hunt beginns.
    /// </summary>
    public override void Enter()
    {
        Debug.Log(Chase);
        //To get the navmeshagent, for navigation
        _agent = _fsm.GetComponent<NavMeshAgent>();
        //Speed of the Sinner
        _agent.speed = 2f;
        //Play fitting animation
        _animationHandler.PlayRun();
        //So the Sinner knows what tag he is looking for
        _player = GameObject.FindWithTag(Player).transform;
    }

    /// <summary>
    /// Initates the process of hunting the player (while in range),
    /// by setting the players coordinates as the destination.
    /// </summary>
    /// <returns></returns>
    public override State Tick()
    {
        if (_player != null)
        {
            //Try to hunt player at his current position
            _agent.SetDestination(_player.position);
        }
        return null;
    }

    /// <summary>
    /// Responsible for managing state stop and animation end.
    /// </summary>
    public override void Exit() 
    {
        Debug.Log(Over);
        _animationHandler.StopRun();
    }
}
