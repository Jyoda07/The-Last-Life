using UnityEngine;

public class LandingState : PlayerState 
{
    public LandingState(PlayerMovement player) : base(player)
    {
    }

    public override void Enter()
    {
        player.animator.Play("Landing");
    }

    public override void Update()
    {
        AnimatorStateInfo state = player.animator.GetCurrentAnimatorStateInfo(0);

        if (state.normalizedTime >= 1f)
        {
            if (player.IsMoving)
            {
                player.ChangeState(player.WalkingState);
            }
            else
            {
                player.ChangeState(player.IdleState);
            }
        }
    }

    public override void Exit()
    {

    }
}
