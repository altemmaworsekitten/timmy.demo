using System;
using Godot;

public partial class GameOver : Control
{
	public override void _Ready()
	{
		GetNode<Button>("VBoxContainer/RetryButton").Pressed += OnRetryPressed;
		GetNode<Button>("VBoxContainer/MainMenuButton").Pressed += OnMainMenuPressed;

		int score = GameStats.FinalScore >= 0 ? GameStats.FinalScore : 0;
		GetNode<Label>("VBoxContainer/ScoreLabel").Text = $"Coins: {score}";
		GD.Print($"[gameover] final score = {GameStats.FinalScore}");
	}

	private void OnRetryPressed()
	{
		GetTree().ChangeSceneToFile("res://MainScene.tscn");
	}

	private void OnMainMenuPressed()
	{
		GetTree().ChangeSceneToFile("res://Scenes/MainMenu.tscn");
	}
}
