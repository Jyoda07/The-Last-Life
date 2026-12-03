using UnityEngine;

public abstract class PlayerState : IState
{
    protected PlayerMovement player;
    protected Animator animator;

    public PlayerState(PlayerMovement player)
    {
        this.player = player;
        animator = player.animator;
    }

    public abstract void Enter();
    public abstract void Update();
    public abstract void Exit();
}