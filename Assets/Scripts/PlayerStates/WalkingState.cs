using UnityEngine;

public class WalkingState : PlayerState
{
    public WalkingState(PlayerMovement player) : base(player)
    {
    }

    public override void Enter()
    {
        animator.Play("Walking");
    }

    public override void Update()
    {
        if (player.JumpRequested)
        {
            player.ChangeState(player.JumpingState);
        }
        else if (player.IsSprinting)
        {
            player.ChangeState(player.SprintingState);
        }
        else if (!player.IsMoving)
        {
            player.ChangeState(player.IdleState);
        }
    }

    public override void Exit()
    {
    }
}
