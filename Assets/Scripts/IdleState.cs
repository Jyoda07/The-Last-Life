using UnityEngine;
public class IdleState : PlayerState
{
    public IdleState(PlayerMovement player) : base(player)
    {
    }

    public override void Enter()
    {
        animator.Play("Idle");
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
    }
}