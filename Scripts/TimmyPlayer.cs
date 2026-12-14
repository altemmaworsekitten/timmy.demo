using Godot;
using System.Collections.Generic;

public partial class TimmyPlayer : CharacterBody2D
{
	[Export] public float Speed { get; set; } = 160f;

	private static readonly Dictionary<Vector2, StringName> WalkAnim = new()
	{
		{ Vector2.Right, "walk" },
		{ Vector2.Left, "walk" },
		{ Vector2.Down, "walk_forward" },
		{ Vector2.Up, "walk_backward" },
	};
	private static readonly StringName IdleAnim = "idle";

	private AnimatedSprite2D _anim;

	private Vector2 _facing = Vector2.Down;

	public override void _Ready()
	{
		_anim = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 input = Input.GetVector("move_left", "move_right", "move_up", "move_down");

		Velocity = input * Speed;
		MoveAndSlide();

		if (input == Vector2.Zero)
		{
			Play(IdleAnim);
		}
		else
		{
			_facing = SnapDirection(input);
			Play(WalkAnim[_facing]);
		}
	}

	private static Vector2 SnapDirection(Vector2 v)
	{
		if (Mathf.Abs(v.X) >= Mathf.Abs(v.Y))
			return v.X > 0f ? Vector2.Right : Vector2.Left;
		return v.Y > 0f ? Vector2.Down : Vector2.Up;
	}

	private void Play(StringName animName)
	{
		_anim.FlipH = _facing == Vector2.Left;
		if (_anim.Animation != animName)
			_anim.Play(animName);
	}
}
