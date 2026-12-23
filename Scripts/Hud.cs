using System;
using Godot;

public partial class Hud : Control
{
	private TimmyPlayer _player;
	private const int MaxStat = 100;

	private TextureProgressBar _healthBar;
	private Label _healthLabel;
	private TextureProgressBar _shieldBar;
	private Label _shieldLabel;
	private Label _coinLabel;
	private Label _speedLabel;

	public override void _Ready()
	{
		_healthBar = GetNode<TextureProgressBar>("CanvasLayer/HP_DP/health_bar");
		_healthLabel = GetNode<Label>("CanvasLayer/HP_DP/health_label");
		_shieldBar = GetNode<TextureProgressBar>("CanvasLayer/HP_DP/shield_bar");
		_shieldLabel = GetNode<Label>("CanvasLayer/HP_DP/shield_label");
		_coinLabel = GetNode<Label>("CanvasLayer/Items/Labels/coin");
		_speedLabel = GetNode<Label>("CanvasLayer/speed_label");

		foreach (var node in GetTree().GetNodesInGroup("player"))
		{
			if (node is TimmyPlayer p && p.IsLocal)
			{
				_player = p;
				break;
			}
		}
		if (_player == null)
			return;
		_player.StatsChanged += UpdateUi;
		UpdateUi();
	}

	public override void _Process(double delta)
	{
		if (_player == null || _speedLabel == null)
			return;

		_speedLabel.Visible = _player.SpeedBoostRemaining > 0.0;
		_speedLabel.Text = $"Speed: {_player.SpeedBoostRemaining:0.0}s";
	}

	private void UpdateUi()
	{
		if (_player == null)
			return;
		_healthBar.MaxValue = MaxStat;
		_healthBar.Value = _player.Health;
		_healthLabel.Text = _player.Health.ToString();
		_shieldBar.MaxValue = MaxStat;
		_shieldBar.Value = Mathf.Min(_player.Shield, MaxStat);
		_shieldLabel.Text = _player.Shield.ToString();
		_coinLabel.Text = _player.Score.ToString();

		if (_speedLabel != null)
		{
			_speedLabel.Visible = _player.SpeedBoostRemaining > 0.0;
			_speedLabel.Text = $"Speed: {_player.SpeedBoostRemaining:0.0}s";
		}
	}
}
