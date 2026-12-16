using Godot;

public partial class Main : Node
{
	private GameState _state = GameState.Playing;

	public override void _Ready()
	{
		var player = GetTree().GetFirstNodeInGroup("player") as TimmyPlayer;
		if (player != null)
			player.Died += OnPlayerDied;
	}

	private void OnPlayerDied()
	{
		SetState(GameState.GameOver);
	}

	private void SetState(GameState newState)
	{
		if (_state == newState)
			return;
		_state = newState;
		switch (newState)
		{
			case GameState.Menu:
				GetTree().ChangeSceneToFile("res://Scenes/MainMenu.tscn");
				break;
			case GameState.Playing:
				break;
			case GameState.GameOver:
				GetTree().ChangeSceneToFile("res://Scenes/GameOver.tscn");
				break;
		}
	}
}
