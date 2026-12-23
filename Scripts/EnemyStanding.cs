using Godot;

public partial class EnemyStanding : CharacterBody2D
{
	[Export] public int Damage { get; set; } = 10;

	// Конус обзора: враг видит игрока только в радиусе SightRange
	// и в секторе FovDeg перед собой.
	[Export] public float SightRange { get; set; } = 90f;
	[Export] public float FovDeg { get; set; } = 90f;

	private Sprite2D _sprite;
	private Vector2 _facing = Vector2.Right;
	private bool _playerVisible;

	public override void _Ready()
	{
		_sprite = GetNode<Sprite2D>("Sprite2D");
		GetNode<Area2D>("AttackZone").BodyEntered += OnAttackZoneBodyEntered;
	}

	public override void _PhysicsProcess(double delta)
	{
		var player = GetTree().GetFirstNodeInGroup("player") as TimmyPlayer;
		if (player == null || !player.IsLocal)
			return;

		bool visible = CanSee(player);
		if (visible != _playerVisible)
		{
			_playerVisible = visible;
			Vector2 to = player.GlobalPosition - GlobalPosition;
			GD.Print($"to={to} dot={_facing.Dot(to.Normalized())} visible={visible}");
		}

		if (visible)
		{
			Vector2 to = player.GlobalPosition - GlobalPosition;
			// Спрайт смотрит в сторону игрока (2D: зеркало, без переворота на 180).
			_sprite.FlipH = to.X < 0f;
			// Враг «запоминает» направление взгляда и дальше следит за целью.
			_facing = to.Normalized();
		}
	}

	/// <summary>Видит ли враг игрока: радиус + конус через dot product.</summary>
	public bool CanSee(TimmyPlayer player)
	{
		Vector2 to = player.GlobalPosition - GlobalPosition;
		if (to.Length() > SightRange)
			return false;

		return _facing.Dot(to.Normalized()) >= Mathf.Cos(Mathf.DegToRad(FovDeg * 0.5f));
	}

	private void OnAttackZoneBodyEntered(Node2D body)
	{
		if (body is TimmyPlayer player && player.IsLocal && CanSee(player))
			player.TakeDamage(Damage);
	}
}
