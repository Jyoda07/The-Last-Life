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
        if (player.JumpRequested)
        {
            player.ChangeState(player.JumpingState);
        }
        if (player.IsMoving)
        {
            player.ChangeState(player.WalkingState);
        }
    }

    public override void Exit()
    {
    }
}