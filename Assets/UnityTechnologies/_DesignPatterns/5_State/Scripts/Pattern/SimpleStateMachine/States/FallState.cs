using UnityEngine;

namespace DesignPatterns.StatePattern
{
    public class FallState : IState
    {
        private PlayerController player;

        private Color meshColor = Color.darkCyan;
        public Color MeshColor { get => meshColor; set => meshColor = value; }

        public FallState(PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            Debug.Log("떨어진다");
        }

        public void Execute()
        {
            if (player.VerticalVelocity > 0)
            {
                player.PlayerStateMachine.TransitionTo(player.PlayerStateMachine.jumpState);
            }

            if (Mathf.Abs(player.CharController.velocity.y) < 0.01f)
            {
                if (Mathf.Abs(player.CharController.velocity.x) > 0.1f || Mathf.Abs(player.CharController.velocity.z) > 0.1f)
                {
                    player.PlayerStateMachine.TransitionTo(player.PlayerStateMachine.walkState);
                }
                else
                {
                    player.PlayerStateMachine.TransitionTo(player.PlayerStateMachine.idleState);
                }
            }
        }

        public void Exit()
        {
            
        }
    }
}