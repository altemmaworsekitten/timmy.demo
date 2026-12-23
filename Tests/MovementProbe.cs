using Godot;
using System.Threading.Tasks;

// Замеры для лабы 8.2:
// 1) диагональ не быстрее оси (Input.GetVector нормализует длину до 1);
// 2) плавная камера не зависит от FPS (экспоненциальное сглаживание).
// Запуск: godot --headless res://Tests/MovementProbe.tscn

public partial class MovementProbe : Node
{
	public override async void _Ready()
	{
		GetNode<NetworkManager>("/root/NetworkManager").StartSinglePlayer();

		var scene = GD.Load<PackedScene>("res://MainScene.tscn").Instantiate();
		AddChild(scene);
		for (int i = 0; i < 5; i++)
			await PhysicsFrame();

		var player = FindPlayer();
		var camera = player.GetNode<Camera2D>("Camera2D");
		var spawn = player.GlobalPosition;

		GD.Print("=== movement (speed and distance over 1s of physics) ===");
		var cases = new[]
		{
			new[] { "move_right" },
			new[] { "move_right", "move_down" },
			new[] { "move_left", "move_up" },
		};
		foreach (var actions in cases)
		{
			player.GlobalPosition = spawn;
			foreach (var a in actions)
				Input.ActionPress(a);
			await PhysicsFrame();

			float speed = player.Velocity.Length();
			var start = player.GlobalPosition;
			for (int i = 0; i < 60; i++)
				await PhysicsFrame();
			float dist = player.GlobalPosition.DistanceTo(start);

			foreach (var a in actions)
				Input.ActionRelease(a);

			GD.Print($"case=[{string.Join(", ", actions)}] speed={speed:F1} px/s dist_1s={dist:F1} px");
			await PhysicsFrame();
		}

		GD.Print("=== sight cone (EnemyStanding) ===");
		var cyclops = scene.GetNode<EnemyStanding>("Cyclops");
		GD.Print($"sight_range={cyclops.SightRange:F0} fov={cyclops.FovDeg:F0}");
		cyclops.CanSee(player);

		player.GlobalPosition = cyclops.GlobalPosition + new Vector2(-50, 0);
		await PhysicsFrame();
		GD.Print($"behind: CanSee={cyclops.CanSee(player)}");

		player.GlobalPosition = cyclops.GlobalPosition + new Vector2(50, 0);
		await PhysicsFrame();
		GD.Print($"front: CanSee={cyclops.CanSee(player)}");

		player.GlobalPosition = cyclops.GlobalPosition + new Vector2(140, 0);
		await PhysicsFrame();
		GD.Print($"front_far(140px): CanSee={cyclops.CanSee(player)}");

		GD.Print("=== camera smoothing (initial offset 300 px, settle over 1s of frames) ===");
		foreach (int fps in new[] { 30, 144 })
		{
			Engine.MaxFps = fps;
			camera.Position = new Vector2(300, 0);
			double acc = 0.0;
			int frames = 0;
			while (acc < 1.0)
			{
				await ProcessFrame();
				acc += GetProcessDeltaTime();
				frames++;
			}
			GD.Print($"target_fps={fps} frames={frames} offset_after_1s={camera.Position.Length():F3} px");
		}

		GetTree().Quit();
	}

	private TimmyPlayer FindPlayer()
	{
		foreach (var node in GetTree().GetNodesInGroup("player"))
		{
			if (node is TimmyPlayer p && p.IsLocal)
				return p;
		}
		foreach (var node in GetTree().GetNodesInGroup("player"))
		{
			if (node is TimmyPlayer p)
				return p;
		}
		return null;
	}

	private async Task PhysicsFrame() => await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
	private async Task ProcessFrame() => await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
}
