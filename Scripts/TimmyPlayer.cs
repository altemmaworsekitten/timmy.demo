using Godot;
using System.Collections.Generic;

public partial class TimmyPlayer : CharacterBody2D
{
	[Export] public float Speed { get; set; } = 160f;
	[Export] public float RunMultiplier { get; set; } = 2f;
	[Export] public Rect2 MapBounds { get; set; } = new(-960, -540, 1920, 1080);
	[Export] public int MaxHealth { get; set; } = 100;

	[Signal] public delegate void StatsChangedEventHandler();
	[Signal] public delegate void DiedEventHandler();

	private int _health;
	public int Health => _health;
	public int Score { get; private set; }
	public int Shield { get; private set; }

	private static readonly Dictionary<Vector2, StringName> WalkAnim = new()
	{
		{ Vector2.Right, "walk" },
		{ Vector2.Left, "walk" },
		{ Vector2.Down, "walk_forward" },
		{ Vector2.Up, "walk_backward" },
	};
	private static readonly StringName IdleAnim = "idle";

	private AnimatedSprite2D _anim;
	private Camera2D _camera;

	private Vector2 _facing = Vector2.Down;

	public override void _Ready()
	{
		_health = MaxHealth;

		_anim = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

		_camera = GetNode<Camera2D>("Camera2D");
		_camera.LimitLeft = (int)MapBounds.Position.X;
		_camera.LimitTop = (int)MapBounds.Position.Y;
		_camera.LimitRight = (int)MapBounds.End.X;
		_camera.LimitBottom = (int)MapBounds.End.Y;
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 input = Input.GetVector("move_left", "move_right", "move_up", "move_down");
		bool running = Input.GetVector("run_left", "run_right", "run_up", "run_down") != Vector2.Zero;
		float speedMultiplier = running ? RunMultiplier : 1f;

		Velocity = input * Speed * speedMultiplier;
		MoveAndSlide();

		GlobalPosition = GlobalPosition.Clamp(MapBounds.Position, MapBounds.End);

		_anim.SpeedScale = speedMultiplier;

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

	public void TakeDamage(int amount)
	{
		_health -= amount;
		GD.Print($"Здоровье: {_health}");
		UpdateStats();
		if (_health <= 0)
			Die();
	}

	private void Die()
	{
		GD.Print("Игрок погиб!");
		EmitSignal(SignalName.Died);
	}

	private void UpdateStats()
	{
		EmitSignal(SignalName.StatsChanged);
	}

	public void AddScore(int amount)
	{
		Score += amount;
		GD.Print($"Ваш счёт: {Score}");
		UpdateStats();
	}

	public void Heal(int amount)
	{
		_health = Mathf.Min(_health + amount, MaxHealth);
		UpdateStats();
	}

	public void AddShield(int amount)
	{
		Shield += amount;
		UpdateStats();
	}

	public async void BoostSpeed(double duration)
	{
		Speed += 50;
		await ToSignal(GetTree().CreateTimer(duration), SceneTreeTimer.SignalName.Timeout);
		Speed -= 50;
	}

	private void Play(StringName animName)
	{
		_anim.FlipH = _facing == Vector2.Left;
		if (_anim.Animation != animName)
			_anim.Play(animName);
	}
}
