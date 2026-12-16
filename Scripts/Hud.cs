using Godot;

public partial class Hud : Control
{
	private TimmyPlayer _player;
	private TextureProgressBar _healthBar;
	private Label _healthLabel;
	private TextureProgressBar _shieldBar;
	private Label _shieldLabel;
	private Label _coinLabel;

	public override void _Ready()
	{
		_healthBar = GetNode<TextureProgressBar>("CanvasLayer/HP_DP/health_bar");
		_healthLabel = GetNode<Label>("CanvasLayer/HP_DP/health_label");
		_shieldBar = GetNode<TextureProgressBar>("CanvasLayer/HP_DP/shield_bar");
		_shieldLabel = GetNode<Label>("CanvasLayer/HP_DP/shield_label");
		_coinLabel = GetNode<Label>("CanvasLayer/Items/Labels/coin");

		_player = GetTree().GetFirstNodeInGroup("player") as TimmyPlayer;
		if (_player == null)
			return;
		_player.StatsChanged += UpdateUi;
		UpdateUi();
	}

	private void UpdateUi()
	{
		if (_player == null)
			return;
		_healthBar.Value = _player.Health;
		_healthLabel.Text = _player.Health.ToString();
		_shieldBar.Value = _player.Shield;
		_shieldLabel.Text = _player.Shield.ToString();
		_coinLabel.Text = _player.Score.ToString();
	}
}
