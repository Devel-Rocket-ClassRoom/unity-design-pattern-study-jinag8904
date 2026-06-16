using DesignPatterns.StateMachines;
using DesignPatterns.StatePattern;
using UnityEngine;

namespace DesignPatterns.StatePattern
{
    public class SprintState : IState
    {
        private Color meshColor = Color.yellow;
        public Color MeshColor { get => meshColor; set => meshColor = value; }

        private PlayerController player;

        public SprintState(PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            // code that runs when we first enter the state
            //Debug.Log("Entering Sprint State");
        }

        public void Execute()
        {
            if (player.CharController.velocity.magnitude < 0.1f)
            {
                player.PlayerStateMachine.TransitionTo(player.PlayerStateMachine.idleState);
            }

            if (!player.IsSprinting)
            {
                player.PlayerStateMachine.TransitionTo(player.PlayerStateMachine.walkState);
            }
        }

        public void Exit()
        {
            // code that runs when we exit the state
        }
    }
}