public class PlayerJumpState : IState
{
    private PlayerMovement player;

    public PlayerJumpState(PlayerMovement player)
    {
        this.player = player;
    }

    public void Enter()
    {
        player.ApplyJumpVelocity();
        player.Animator.SetBool("isJumping", true);
    }

    public void Tick()
    {
        player.Move(player.IsSprinting ? player.SprintSpeed : player.WalkSpeed);

        if (player.VerticalVelocity <= 0f)
            player.machine.ChangeState(player.fallingState);
    }

    public void Exit()
    {
        player.Animator.SetBool("isJumping", false);
    }
}
