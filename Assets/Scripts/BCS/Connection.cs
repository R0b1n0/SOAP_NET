using FishNet.Object;
using UnityEngine;

public class Connection : NetworkBehaviour
{
    public static Connection localClient;
    public static Connection server;
    public static bool IsServer { get { return server != null; } }
    public static bool IsServerOnly { get { return server != null && localClient == null; } }
    public static bool IsClientOnly { get { return localClient != null && server == null; } }

    public uint LocalTick { get { return TimeManager.Tick; } }
    public double DeltaTick { get { return TimeManager.TickDelta; } }
    public float fDeltaTick { get { return (float)DeltaTick; } }

    [SerializeField] NetworkBehaviour player;

    public override void OnStartClient()
    {
        base.OnStartClient();

        if (IsOwner)
        {
            CreatePlayer();
            Debug.Log($"Client {OwnerId} just spawned");
        }

        if (OwnerId == LocalConnection.ClientId)
        {
            Debug.Log("I'm a client");
            localClient = this;

        }
    }

    public override void OnStartServer()
    {
        base.OnStartServer();

        if (NetworkManager.IsServerStarted && LocalConnection.ClientId == OwnerId && server == null)
        {
            Debug.Log("I'm a server");
            server = this;
        }
    }

    [ServerRpc]
    private void CreatePlayer()
    {
        NetworkBehaviour playerGo = Instantiate(player, transform.position, Quaternion.identity);
        Spawn(playerGo, Owner);
    }
}
