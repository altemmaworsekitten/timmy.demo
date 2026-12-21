using Godot;

public partial class Main : Node
{
	private GameState _state = GameState.Playing;
	private TimmyPlayer _player;

	public override void _Ready()
	{
		_player = GetTree().GetFirstNodeInGroup("player") as TimmyPlayer;
		if (_player != null)
			_player.Died += OnPlayerDied;
	}

	private void OnPlayerDied()
	{
		if (_player != null)
			GameStats.FinalScore = _player.Score;

		GetTree().Paused = false;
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
