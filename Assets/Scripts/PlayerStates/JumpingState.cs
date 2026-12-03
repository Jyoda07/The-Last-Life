public class JumpingState : PlayerState
{
    private bool hasLeftGround;

    public JumpingState(PlayerMovement player) : base(player)
    {
    }

    public override void Enter()
    {
        player.animator.Play("Jump up");
        hasLeftGround = false;
    }

    public override void Update()
    {
        if (!player.IsGrounded)
        {
            hasLeftGround = true;
        }

        if (hasLeftGround && player.IsGrounded)
        {
            player.ChangeState(player.LandingState);
        }
    }

    public override void Exit()
    {
    }
}