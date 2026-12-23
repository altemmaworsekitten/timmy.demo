using Godot;

/// <summary>
/// Сетевой менеджер (autoload): host/join через ENet, спавн игроков на сервере,
/// удаление объектов отключившихся пиров.
/// </summary>
public partial class NetworkManager : Node
{
	[Signal] public delegate void ConnectionFailedEventHandler();
	[Signal] public delegate void ConnectionSucceededEventHandler();
	[Signal] public delegate void ServerDisconnectedEventHandler();
	[Signal] public delegate void PlayerListChangedEventHandler();

	private const int DefaultPort = 7777;
	private const string PlayerScenePath = "res://Scenes/Player.tscn";

	private MultiplayerSpawner _spawner;
	private Node _players;
	private bool _online;
	private bool _singlePlayer;

	public bool IsOnline => _online;
	public bool IsSinglePlayer => _singlePlayer;
	public bool IsServer => Multiplayer.IsServer();

	public override void _Ready()
	{
		Multiplayer.PeerConnected += OnPeerConnected;
		Multiplayer.PeerDisconnected += OnPeerDisconnected;
		Multiplayer.ConnectedToServer += OnConnectedToServer;
		Multiplayer.ConnectionFailed += OnConnectionFailed;
		Multiplayer.ServerDisconnected += OnServerDisconnected;
	}

	/// <summary>Вызывается уровнем: отдаёт контейнер Players и спавнер.</summary>
	public void SetupLevel(Node players, MultiplayerSpawner spawner)
	{
		_players = players;
		_spawner = spawner;
		_spawner.AddSpawnableScene(PlayerScenePath);
	}

	/// <summary>Одиночная игра: уровень сам создаст локального игрока.</summary>
	public void StartSinglePlayer()
	{
		_singlePlayer = true;
	}

	public void HostGame(int port = DefaultPort)
	{
		var peer = new ENetMultiplayerPeer();
		Error err = peer.CreateServer(port);
		if (err != Error.Ok)
		{
			GD.PushError($"[net] cannot host on {port}: {err}");
			return;
		}
		Multiplayer.MultiplayerPeer = peer;
		_online = true;
		GD.Print($"[net] hosting on {port}, id={Multiplayer.GetUniqueId()}");
		// Если уровень уже загружен (сцена открыта до Host), спавним своего игрока сразу.
		if (_players != null)
			SpawnPlayerFor(Multiplayer.GetUniqueId());
	}

	public void JoinGame(string hostIp, int port = DefaultPort)
	{
		var peer = new ENetMultiplayerPeer();
		Error err = peer.CreateClient(hostIp, port);
		if (err != Error.Ok)
		{
			GD.PushError($"[net] cannot connect to {hostIp}:{port}: {err}");
			return;
		}
		Multiplayer.MultiplayerPeer = peer;
		_online = true;
		GD.Print($"[net] connecting to {hostIp}:{port}");
	}

	public void Disconnect()
	{
		if (Multiplayer.MultiplayerPeer != null)
			Multiplayer.MultiplayerPeer.Close();
		_online = false;
		_singlePlayer = false;
		ClearPlayers();
	}

	/// <summary>Сервер создаёт игрока и добавляет в контейнер Players. Савнер реплицирует его остальным.</summary>
	public void SpawnPlayerFor(int peerId)
	{
		if (_players == null)
			return;

		foreach (Node node in _players.GetChildren())
		{
			if (node is TimmyPlayer p
				&& p.GetMultiplayerAuthority() == peerId
				&& !p.IsQueuedForDeletion())
				return;
		}

		var scene = GD.Load<PackedScene>(PlayerScenePath);
		var player = (TimmyPlayer)scene.Instantiate();
		player.Name = "Player" + peerId;
		player.SetMultiplayerAuthority(peerId);
		_players.AddChild(player);
		GD.Print($"[net] spawned Player{peerId} on {(Multiplayer.IsServer() ? "server" : "client")}");
		EmitSignal(SignalName.PlayerListChanged);
	}

	[Rpc(MultiplayerApi.RpcMode.Authority, CallLocal = true, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	public void ServerBroadcast(string message)
	{
		GD.Print($"[server] {message}");
	}

	[Rpc(MultiplayerApi.RpcMode.AnyPeer, CallLocal = true, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	public void RequestSpawn()
	{
		if (!Multiplayer.IsServer())
			return;

		int peerId = Multiplayer.GetRemoteSenderId();
		// Клиент запрашивает спавн, только если у него ещё нет своего игрока.
		// Пересоздаём, чтобы гарантированно улетело на этот пир.
		foreach (Node node in _players.GetChildren())
		{
			if (node is TimmyPlayer p && p.GetMultiplayerAuthority() == peerId)
			{
				_players.RemoveChild(p);
				p.QueueFree();
			}
		}
		SpawnPlayerFor(peerId);
	}

	private void ClearPlayers()
	{
		if (_players == null)
			return;
		foreach (Node child in _players.GetChildren())
			child.QueueFree();
	}

	private void OnPeerConnected(long id)
	{
		GD.Print($"[net] peer connected: {id}");
		if (Multiplayer.IsServer())
			SpawnPlayerFor((int)id);
	}

	private void OnPeerDisconnected(long id)
	{
		GD.Print($"[net] peer disconnected: {id}");
		if (_players == null)
			return;
		foreach (Node child in _players.GetChildren())
		{
			if (child is TimmyPlayer p && p.GetMultiplayerAuthority() == id)
				p.QueueFree();
		}
		EmitSignal(SignalName.PlayerListChanged);
	}

	private void OnConnectedToServer()
	{
		GD.Print($"[net] connected to server, id={Multiplayer.GetUniqueId()}");
		EmitSignal(SignalName.ConnectionSucceeded);
	}

	private void OnConnectionFailed()
	{
		GD.Print("[net] connection failed");
		_online = false;
		EmitSignal(SignalName.ConnectionFailed);
	}

	private void OnServerDisconnected()
	{
		GD.Print("[net] server disconnected");
		_online = false;
		ClearPlayers();
		EmitSignal(SignalName.ServerDisconnected);
	}
}
