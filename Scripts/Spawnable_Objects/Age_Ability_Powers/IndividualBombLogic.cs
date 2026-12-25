using Godot;
using System;
using System.Collections.Generic;
using System.Transactions;

namespace Erikduss
{
	public partial class IndividualBombLogic : RigidBody2D
	{
        public Enums.TeamOwner bombOwner = Enums.TeamOwner.NONE;
        private Vector2 savedVelocityBeforePause = Vector2.Zero;
        private bool setVelocity = false;

        // Called when the node enters the scene tree for the first time.
        public override void _Ready()
		{
        }

		// Called every frame. 'delta' is the elapsed time since the previous frame.
		public override void _Process(double delta)
		{
            HandlePausingPhysics();
		}

        private void HandlePausingPhysics()
        {
            if (GameManager.Instance.gameIsPaused)
            {
                if (!setVelocity)
                {
                    savedVelocityBeforePause = LinearVelocity;
                    LinearVelocity = Vector2.Zero;
                    GravityScale = 0;
                    setVelocity = true;
                }
            }
            else
            {
                if (setVelocity)
                {
                    LinearVelocity = savedVelocityBeforePause;
                    GravityScale = 0.1f;
                    setVelocity = false;

                    savedVelocityBeforePause = Vector2.Zero;
                }
            }
        }

        public void OnCollisionEnter(Node2D body)
        {
            EffectsAndProjectilesSpawner.Instance.SpawnBombImpactAtPosition(this.GlobalPosition, bombOwner);

            QueueFree();
        }
    }
}
