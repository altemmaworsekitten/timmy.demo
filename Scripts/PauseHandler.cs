using Godot;

public partial class PauseHandler : Node
{
	private Control _pauseOverlay;
	private bool _paused;

	public override void _Ready()
	{
		ProcessMode = Node.ProcessModeEnum.Always;
		SetProcessInput(true);

		_paused = false;
		GetTree().Paused = false;

		_pauseOverlay = GetNodeOrNull<Control>("../UI/CanvasLayer/PauseOverlay");
		if (_pauseOverlay != null)
		{
			_pauseOverlay.Visible = false;
			_pauseOverlay.ProcessMode = Node.ProcessModeEnum.Always;
		}
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventKey key && !key.Pressed)
			return;
		if (!@event.IsActionPressed("ui_cancel"))
			return;

		_paused = !_paused;
		GetTree().Paused = _paused;

		if (_pauseOverlay != null)
			_pauseOverlay.Visible = _paused;
	}
}
