using Godot;

public partial class MainMenu : Control
{
	public override void _Ready()
	{
		GetNode<Button>("VBoxContainer/StartGame").Pressed += OnStartGamePressed;
		GetNode<Button>("VBoxContainer/Host").Pressed += OnHostPressed;
		GetNode<Button>("VBoxContainer/Join").Pressed += OnJoinPressed;
		GetNode<Button>("VBoxContainer/Exit").Pressed += OnExitPressed;
	}

	private void OnStartGamePressed()
	{
		GetNode<NetworkManager>("/root/NetworkManager").StartSinglePlayer();
		GetTree().ChangeSceneToFile("res://MainScene.tscn");
	}

	private void OnHostPressed()
	{
		GetNode<NetworkManager>("/root/NetworkManager").HostGame();
		GetTree().ChangeSceneToFile("res://MainScene.tscn");
	}

	private void OnJoinPressed()
	{
		string ip = GetNode<LineEdit>("VBoxContainer/IpEdit").Text;
		GetNode<NetworkManager>("/root/NetworkManager").JoinGame(ip);
		GetTree().ChangeSceneToFile("res://MainScene.tscn");
	}

	private void OnExitPressed()
	{
		GetTree().Quit();
	}
}
