using Godot;

public partial class MainMenu : Control
{
	public override void _Ready()
	{
		GetNode<Button>("VBoxContainer/StartGame").Pressed += OnStartGamePressed;
		GetNode<Button>("VBoxContainer/Exit").Pressed += OnExitPressed;
	}

	private void OnStartGamePressed()
	{
		GetTree().ChangeSceneToFile("res://MainScene.tscn");
	}

	private void OnExitPressed()
	{
		GetTree().Quit();
	}
}
