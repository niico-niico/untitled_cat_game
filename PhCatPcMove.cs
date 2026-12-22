using Godot;
using System;

public partial class PhCatPcMove : CharacterBody2D
{
	public const float Speed = 900.0f;
	public const float JumpVelocity = -500.0f;
	public const float ClimbSpeed = 450.0f;
	public const float ClimbDuration = 2.0f;
	private float ClimbTime = ClimbDuration;

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

				
		if (!IsOnWall())
		{
			ClimbTime = ClimbDuration;
		}
		
		bool onClimbableWall = CanClimbWall();

		// Handle Jump.
		if (Input.IsActionJustPressed("ui_accept") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
		}
		
		bool isClimbing = onClimbableWall && Input.IsActionPressed("ui_climb") && ClimbTime>0;
		
		if(isClimbing)
		{
			velocity.Y = -ClimbSpeed;
			ClimbTime -= (float)delta;
		}
		else
		{
			// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}
		}

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 direction = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
		if (direction != Vector2.Zero)
		{
			velocity.X = direction.X * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
		}

		Velocity = velocity;
		MoveAndSlide();
	}
	private bool CanClimbWall()
	{
		if (!IsOnWall())
			return false;

		for (int i = 0; i < GetSlideCollisionCount(); i++)
		{
			KinematicCollision2D collision = GetSlideCollision(i);
			
			if (collision.GetCollider() is Node colliderNode)
			{
				// Verify it's in the "climbable" group and is a vertical wall surface
				if (colliderNode.IsInGroup("climbable") && Mathf.Abs(collision.GetNormal().X) > 0.5f)
				{
					return true;
				}
			}
		}

		return false;
  	}
}
