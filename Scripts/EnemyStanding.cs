using Godot;

public partial class EnemyStanding : CharacterBody2D
{
	[Export] public int Damage { get; set; } = 10;

	public override void _Ready()
	{
		GetNode<Area2D>("AttackZone").BodyEntered += OnAttackZoneBodyEntered;
	}

	private void OnAttackZoneBodyEntered(Node2D body)
	{
		if (body is TimmyPlayer player)
			player.TakeDamage(Damage);
	}
}
