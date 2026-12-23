using Godot;

public partial class PickupItem : Area2D
{
	[Export] public string ItemType { get; set; } = "coin";

	private bool _collected;
	private Tween _floatTween;

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
		FloatLoop();
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is TimmyPlayer player && player.IsLocal)
		{
			ApplyEffect(player);
			AnimateAndRemove();
		}
	}

	private void ApplyEffect(TimmyPlayer player)
	{
		switch (ItemType)
		{
			case "coin":   player.AddScore(10);   break;
			case "health": player.Heal(20);       break;
			case "shield": player.AddShield(10);  break;
			case "speed":  player.BoostSpeed(5);  break;
		}
	}

	private async void FloatLoop()
	{
		while (!_collected)
		{
			_floatTween = CreateTween();
			_floatTween.TweenProperty(this, "position:y", Position.Y - 5f, 0.5f);
			await ToSignal(_floatTween, Tween.SignalName.Finished);
			if (_collected) return;
			_floatTween = CreateTween();
			_floatTween.TweenProperty(this, "position:y", Position.Y + 5f, 0.5f);
			await ToSignal(_floatTween, Tween.SignalName.Finished);
		}
	}

	private async void AnimateAndRemove()
	{
		_collected = true;
		_floatTween?.Kill();
		var tween = CreateTween();
		tween.TweenProperty(this, "modulate:a", 0.0f, 0.5f);
		await ToSignal(tween, Tween.SignalName.Finished);
		QueueFree();
	}
}
