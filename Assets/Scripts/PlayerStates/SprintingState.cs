using UnityEngine;

public class SprintingState : PlayerState
{
    public SprintingState(PlayerMovement player):base(player)
    {
    }

    public override void Enter()
    {
        player.animator.Play("Sprinting");
    }

    public override void Update()
    {
        if(player.JumpRequested)
        {
            player.ChangeState(player.JumpingState);
        }
        else if (!player.IsMoving)
        {
            player.ChangeState(player.IdleState);
        }
        else if (!player.IsSprinting)
        {
            player.ChangeState(player.WalkingState);
        }
    }

    public override void Exit()
    {
    }
}
