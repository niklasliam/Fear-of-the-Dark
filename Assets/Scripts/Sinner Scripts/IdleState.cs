using UnityEngine;

/// <summary>
/// The idle state, the sinner will stay in this state, until the player activates the trigger,
/// after that, the Sinner won't ever go back to this state.
/// </summary>
public class IdleState : State
{
    private Animator _animator;
    private SinnerAnimations _animationHandler;
    public IdleState(FSM fsm, SinnerAnimations animationHandler) : base(fsm)
    {
        _animationHandler = animationHandler;
    }

    /// <summary>
    /// Will initiate the Idle state and play the animation.
    /// </summary>
    public override void Enter()
    {
        base.Enter();

        _animationHandler.PlayIdle();
    }

    /// <summary>
    /// Will stay idle, as long as the forest trigger isn't activated.
    /// </summary>
    /// <returns></returns>
    public override State Tick()
    {
        return null;
    }
}
