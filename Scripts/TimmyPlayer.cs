using System;
using Godot;
using System.Collections.Generic;

public partial class TimmyPlayer : CharacterBody2D
{
	[Export] public float Speed { get; set; } = 160f;
	[Export] public float RunMultiplier { get; set; } = 2f;
	[Export] public Rect2 MapBounds { get; set; } = new(-960, -540, 1920, 1080);
	[Export] public int MaxHealth { get; set; } = 100;
	[Export] public double InvulnerabilityDuration { get; set; } = 1.0;
	[Export] public float CameraSmoothing { get; set; } = 8f;

	[Signal] public delegate void StatsChangedEventHandler();
	[Signal] public delegate void DiedEventHandler();

	private int _health;
	public int Health => _health;
	public int Score { get; private set; }
	public int Shield { get; private set; }

	private double _invulnerabilityRemaining;
	public bool IsInvulnerable => _invulnerabilityRemaining > 0.0;

	private double _speedBoostRemaining;
	public double SpeedBoostRemaining => _speedBoostRemaining;

	/// <summary>Локальный ли игрок: его authority совпадает с id этого пира.</summary>
	public bool IsLocal => IsMultiplayerAuthority();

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

	public override void _EnterTree()
	{
		base._EnterTree();
		// Спавнер называет узел "Player<peer id>" до добавления в дерево,
		// поэтому клиент может восстановить свой authority здесь, а не в _Ready.
		string name = Name.ToString();
		if (name.StartsWith("Player", StringComparison.Ordinal)
			&& int.TryParse(name.Substring("Player".Length), out int peerId))
			SetMultiplayerAuthority(peerId);
	}

	public override void _Ready()
	{
		_health = MaxHealth;

		_anim = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

		_camera = GetNode<Camera2D>("Camera2D");
		_camera.LimitLeft = (int)MapBounds.Position.X;
		_camera.LimitTop = (int)MapBounds.Position.Y;
		_camera.LimitRight = (int)MapBounds.End.X;
		_camera.LimitBottom = (int)MapBounds.End.Y;
		// Камера только у локального игрока: иначе камеры дерутся за экран.
		_camera.Enabled = IsLocal;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!IsLocal)
			return;

		if (_invulnerabilityRemaining > 0.0)
		{
			_invulnerabilityRemaining -= delta;
			if (_invulnerabilityRemaining < 0.0)
				_invulnerabilityRemaining = 0.0;
		}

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

		if (Input.IsActionJustPressed("interact"))
			Rpc(nameof(NetworkAction), "interact");
	}

	public override void _Process(double delta)
	{
		if (!IsLocal)
			return;

		// Плавное следование камеры: экспоненциальное сглаживание, не зависит от FPS.
		float t = 1f - Mathf.Exp(-CameraSmoothing * (float)delta);
		_camera.Position = _camera.Position.Lerp(Vector2.Zero, t);

		if (_speedBoostRemaining <= 0.0)
			return;

		_speedBoostRemaining -= delta;
		if (_speedBoostRemaining < 0.0)
			_speedBoostRemaining = 0.0;
	}

	private static Vector2 SnapDirection(Vector2 v)
	{
		if (Mathf.Abs(v.X) >= Mathf.Abs(v.Y))
			return v.X > 0f ? Vector2.Right : Vector2.Left;
		return v.Y > 0f ? Vector2.Down : Vector2.Up;
	}

	public void TakeDamage(int amount)
	{
		if (IsInvulnerable)
			return;

		_health = Mathf.Max(_health - amount, 0);
		_invulnerabilityRemaining = InvulnerabilityDuration;
		GD.Print($"Health: {_health}");
		UpdateStats();
		if (_health <= 0)
			Die();
	}

	private void Die()
	{
		GD.Print("Player died!");
		EmitSignal(SignalName.Died);
	}

	private void UpdateStats()
	{
		EmitSignal(SignalName.StatsChanged);
	}

	public void AddScore(int amount)
	{
		Score += amount;
		GD.Print($"Score: {Score}");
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

	private float _speedBonus = 50f;

	public async void BoostSpeed(double duration)
	{
		_speedBoostRemaining = duration;
		Speed += _speedBonus;
		GD.Print($"Speed boost: {duration:0.0}s (+{_speedBonus})");
		UpdateStats();
		await ToSignal(GetTree().CreateTimer(duration), SceneTreeTimer.SignalName.Timeout);
		if (Mathf.Abs(_speedBoostRemaining) < 0.0001f)
		{
			Speed -= _speedBonus;
			GD.Print($"Speed boost ended (speed back to {Speed})");
			UpdateStats();
		}
	}

	[Rpc(MultiplayerApi.RpcMode.AnyPeer, CallLocal = true, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	public void NetworkAction(string action)
	{
		int sender = Multiplayer.GetRemoteSenderId();
		GD.Print($"[rpc] {action} from {sender}, authority={GetMultiplayerAuthority()}");
		if (!Multiplayer.IsServer())
			return;
		if (sender != GetMultiplayerAuthority())
		{
			GD.Print($"[rpc] rejected: {sender} does not own this player ({GetMultiplayerAuthority()})");
			return;
		}
		GetNode<NetworkManager>("/root/NetworkManager").ServerBroadcast($"{sender} did {action}");
	}

	private void Play(StringName animName)
	{
		_anim.FlipH = _facing == Vector2.Left;
		if (_anim.Animation != animName)
			_anim.Play(animName);
	}
}
