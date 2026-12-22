using UnityEngine;

/// <summary>
/// Abstract basic state for the FSM.
/// </summary>
public abstract class State 
{
    protected readonly FSM _fsm;

    protected State(FSM fsm)
    {
        _fsm = fsm;
    }

    public virtual void Enter() { Debug.Log($"{GetType()} entered"); }
    public abstract State Tick();
    public virtual void Exit() { Debug.Log($"{GetType()} exited"); }
}
