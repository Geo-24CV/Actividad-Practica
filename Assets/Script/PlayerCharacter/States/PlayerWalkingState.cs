public class PlayerWalkingState : IState
{
    private PlayerMovement player;

    public PlayerWalkingState(PlayerMovement player)
    {
        this.player = player;
    }

    public void Enter()
    {
        player.Animator.SetBool("isWalking", true);
    }

    public void Tick()
    {
        player.Move(player.WalkSpeed);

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
        player.Animator.SetBool("isWalking", false);
    }
}
