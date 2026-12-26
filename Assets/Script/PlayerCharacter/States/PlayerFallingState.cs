public class PlayerFallingState : IState
{
    private PlayerMovement player;

    public PlayerFallingState(PlayerMovement player)
    {
        this.player = player;
    }

    public void Enter()
    {
        player.Animator.SetBool("isFalling", true);
    }

    public void Tick()
    {
        player.Move(player.IsSprinting ? player.SprintSpeed : player.WalkSpeed);

        if (player.IsGrounded)
            player.machine.ChangeState(player.GroundState());
    }

    public void Exit()
    {
        player.Animator.SetBool("isFalling", false);
    }
}
