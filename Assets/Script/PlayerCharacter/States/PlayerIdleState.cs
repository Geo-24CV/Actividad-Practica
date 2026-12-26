using UnityEngine;

public class PlayerIdleState : IState
{
    private PlayerMovement player;
    private float timer;
    private int index;

    public PlayerIdleState(PlayerMovement player)
    {
        this.player = player;
    }

    public void Enter()
    {
        timer = 0f;
        index = 0;
        player.Animator.SetInteger("idleIndex", index);
    }

    public void Tick()
    {
        player.Move(0f);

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
        if (player.IsMoving)
        {
            player.machine.ChangeState(player.GroundState());
            return;
        }

        ChangeIdleRandomly();
    }

    public void Exit()
    {
        player.Animator.SetInteger("idleIndex", 0);
    }

    private void ChangeIdleRandomly()
    {
        if (player.IdleCount < 2) return;

        timer += Time.deltaTime;
        if (timer < player.IdleChangeTime) return;

        timer = 0f;
        // Sumar de 1 a (cantidad - 1) garantiza que no se repita el actual
        index = (index + Random.Range(1, player.IdleCount)) % player.IdleCount;
        player.Animator.SetInteger("idleIndex", index);
    }
}
