using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// In the investigate state, the Sinner will walk around the forest and
/// go from one (invisilbe) waypoint to the next, when he finds the player in detection range however,
/// the chase state will initiate.
/// </summary>
public class InvestigateState : State
{
    private const string Where = "Where are you...?";
    private const string End = "Investigation ended";

    private NavMeshAgent _agent;
    private Transform[] _waypoints;
    private int currentWayPoint = 0;
    private Animator _animator;
    private SinnerAnimations _animationHandler;
    public InvestigateState(FSM fsm, Transform[] waypoints, SinnerAnimations animationHandler) : base(fsm)
    {
        _waypoints = waypoints;
        _animationHandler = animationHandler;
    }

    /// <summary>
    /// The Sinner has a fixed investigation speed and will walk,
    /// to the fixed waypoints and search for the player.
    /// </summary>
    public override void Enter()
    {
        Debug.Log(Where);
        //To get the navmeshagent, for navigation
        _agent = _fsm.GetComponent<NavMeshAgent>();
        //Sinner speed
        _agent.speed = 0.1f;
        //Play fitting animation
        _animationHandler.StopIdle();
        _animationHandler.PlayWalk();

        //Sinner goes from waypoint to waypoint
        if (_waypoints.Length > 0)
        {
            _agent.SetDestination(_waypoints[currentWayPoint].position);
        }
    }

    /// <summary>
    /// When the Sinner is close enough to the active waypoint 
    /// (chosen randomly), he goes to the next waypoint.
    /// </summary>
    /// <returns></returns>
    public override State Tick()
    {
        if (!_agent.pathPending && _agent.remainingDistance < 0.5f)
        {
            currentWayPoint = Random.Range(0, _waypoints.Length) ; 
            _agent.SetDestination(_waypoints[currentWayPoint].position);
        }
        return null;
    }

    /// <summary>
    /// Responsible for managing state stop and animation end.
    /// </summary>
    public override void Exit()
    {
        Debug.Log(End);
        _animationHandler.StopWalk();
    }
}
