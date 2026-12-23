using Godot;
using System.Linq;
using System.Threading.Tasks;

// Лаба 9.2: два процесса (host и join) в локальной сети.
// Запуск: godot --headless res://Tests/NetworkProbe.tscn -- --host
//         godot --headless res://Tests/NetworkProbe.tscn -- --join

public partial class NetworkProbe : Node
{
	public override async void _Ready()
	{
		bool isHost = OS.GetCmdlineUserArgs().Contains("--host");
		var manager = GetNode<NetworkManager>("/root/NetworkManager");

		// Сначала уровень (чтобы существовал Players), потом сеть.
		var level = GD.Load<PackedScene>("res://MainScene.tscn").Instantiate();
		AddChild(level);
		await Wait(0.1);

		if (isHost)
			manager.HostGame(7777);
		else
			manager.JoinGame("127.0.0.1", 7777);

		var players = level.GetNode<Node>("Players");
		bool ready = await WaitForPlayers(players, 2, 5f);
		PrintState("after-connect", players);

		var local = LocalPlayer(players);
		if (local != null)
			local.GlobalPosition = new Vector2(123, 45);

		await Wait(2.0);
		PrintState("after-move", players);

		if (local != null)
			local.Rpc(nameof(TimmyPlayer.NetworkAction), "interact");
		await Wait(0.5);

		if (!isHost)
		{
			GD.Print("PROBE join done");
			GetTree().Quit();
			return;
		}

		await Wait(2.0);
		PrintState("after-disconnect", players);
		GetTree().Quit();
	}

	private async Task<bool> WaitForPlayers(Node players, int count, float timeout)
	{
		double elapsed = 0.0;
		while (players.GetChildCount() < count && elapsed < timeout)
		{
			await Wait(0.1);
			elapsed += 0.1;
		}
		return players.GetChildCount() >= count;
	}

	private static TimmyPlayer LocalPlayer(Node players)
	{
		foreach (var node in players.GetChildren())
		{
			if (node is TimmyPlayer p && p.IsLocal)
				return p;
		}
		return null;
	}

	private void PrintState(string tag, Node players)
	{
		GD.Print($"PROBE {tag} id={Multiplayer.GetUniqueId()} count={players.GetChildCount()}");
		foreach (Node player in players.GetChildren())
		{
			if (player is TimmyPlayer p)
				GD.Print($"PROBE   {p.Name} auth={p.GetMultiplayerAuthority()} pos={p.GlobalPosition}");
		}
	}

	private async Task Wait(double seconds)
	{
		await ToSignal(GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
	}
}
