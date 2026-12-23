using Godot;

public partial class AcidTrap : Area2D
{
	[Export] public int Damage { get; set; } = 5;

	private bool _triggered;

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
	}

	private void OnBodyEntered(Node2D body)
	{
		if (_triggered)
			return;

		if (body is TimmyPlayer player && player.IsLocal)
		{
			_triggered = true;
			player.TakeDamage(Damage);
			AnimateAndRemove();
		}
	}

	private void AnimateAndRemove()
	{
		SetMonitorable(false);
		SetMonitoring(false);
		var tween = CreateTween();
		tween.TweenProperty(this, "modulate:a", 0.0f, 0.25f);
		tween.TweenCallback(Callable.From(QueueFree));
	}
}
