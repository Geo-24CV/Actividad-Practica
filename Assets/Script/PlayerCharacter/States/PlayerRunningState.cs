public class PlayerRunningState : IState
{
    private PlayerMovement player;

    public PlayerRunningState(PlayerMovement player)
    {
        this.player = player;
    }

    public void Enter()
    {
        player.Animator.SetBool("isRunning", true);
    }

    public void Tick()
    {
        player.Move(player.SprintSpeed);

        if (player.JumpPressed && player.IsGrounded)
        {
            player.machine.ChangeState(player.jumpState);
            return;
        }
        if (player.StartedFalling)
        {
            player.machine.ChangeState(player.fallingState);
            return;
        }

        // Si el estado es el mismo, ChangeState no hace nada
        player.machine.ChangeState(player.GroundState());
    }

    public void Exit()
    {
        player.Animator.SetBool("isRunning", false);
    }
}
