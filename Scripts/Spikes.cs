using Godot;

public partial class Spikes : Area2D
{
	[Export] public int Damage { get; set; } = 20;

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body.IsInGroup("player") && body is TimmyPlayer player && player.IsLocal)
			player.TakeDamage(Damage);
	}
}
