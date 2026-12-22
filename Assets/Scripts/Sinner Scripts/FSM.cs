using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// This is the finite state machine, 
/// the manager of the different states that the Sinner posesses.
/// </summary>
public class FSM : MonoBehaviour
{
    private State _currentState;
    public State IdleState { get; private set; }
    public State InvestigateState { get; private set; }
    public State ChaseState { get; private set; }
    public State FlashedState { get; private set; }

    [Header("Investigate State")]
    [SerializeField] public Transform[] _waypoints;


    /// <summary>
    /// Every state will be assigned to a reference for 
    /// the FSM and an individual animation.
    /// </summary>
    private void Start()
    {
        //The forest surface registers its NavMesh before Start is called
        NavMeshAgent _agent = GetComponent<NavMeshAgent>();
        if (_agent != null) _agent.enabled = true;

        IdleState = new IdleState(this, GetComponent<SinnerAnimations>());
        InvestigateState = new InvestigateState(this, _waypoints, GetComponent<SinnerAnimations>());
        ChaseState = new ChaseState(this, GetComponent<SinnerAnimations>());
        FlashedState = new FlashedState(this, GetComponent<SinnerAnimations>());

        ChangeState(IdleState);
    }

    /// <summary>
    /// Will update the current frame and change the state if needed.
    /// </summary>
    private void Update()
    {
        if (_currentState != null)
        {
            var _nextState = _currentState.Tick();
            if (_nextState != null)
            {
                ChangeState(_nextState);
            }
        }
    }

    /// <summary>
    /// To ensure that transitions, work properly with an Exit and Start.
    /// </summary>
    public void ChangeState(State _newState)
    {
        if (_currentState != null)
        {
            _currentState.Exit();
        }

        _currentState = _newState;

        if (_currentState != null)
        {
            _currentState.Enter();
        }
    }
}
