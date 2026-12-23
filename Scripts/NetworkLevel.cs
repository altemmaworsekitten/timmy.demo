using Godot;

/// <summary>
/// Уровень: связывает NetworkManager со спавнером и контейнером Players.
/// Сервер создаёт своего игрока сам; клиент просит сервер заспавнить его
/// после успешного подключения (RPC до подключения теряется).
/// </summary>
public partial class NetworkLevel : Node
{
	public override void _Ready()
	{
		var manager = GetNode<NetworkManager>("/root/NetworkManager");
		manager.SetupLevel(GetNode<Node>("../Players"), GetNode<MultiplayerSpawner>("../Spawner"));

		// Без подключения MultiplayerPeer — это OfflineMultiplayerPeer,
		// поэтому проверяем тип, а не null.
		bool online = Multiplayer.MultiplayerPeer is not OfflineMultiplayerPeer;

		if (manager.IsSinglePlayer)
		{
			// Одиночная игра: игрок создаётся как обычно.
			manager.SpawnPlayerFor(1);
			return;
		}

		if (online)
		{
			if (Multiplayer.IsServer())
			{
				manager.SpawnPlayerFor(Multiplayer.GetUniqueId());
				return;
			}
			if (manager.IsOnline && HasLocalPlayer())
				return;
		}

		manager.ConnectionSucceeded += OnConnected;
		if (online && Multiplayer.MultiplayerPeer.GetConnectionStatus() == MultiplayerPeer.ConnectionStatus.Connected)
			OnConnected();
	}

	private void OnConnected()
	{
		var manager = GetNode<NetworkManager>("/root/NetworkManager");
		if (manager.IsOnline && !HasLocalPlayer())
			manager.RequestSpawn();
	}

	private bool HasLocalPlayer()
	{
		foreach (Node node in GetNode<Node>("../Players").GetChildren())
		{
			if (node is TimmyPlayer p && p.IsLocal)
				return true;
		}
		return false;
	}
}
