using FishNet.Object;
using UnityEngine;

public class SystemAuthoring : NetworkBehaviour
{
    [SerializeField] NetworkBehaviour dummySystem;

    public override void OnStartServer()
    {
        base.OnStartServer();
        CreateSystem();
    }

    [ServerRpc]
    private void CreateSystem()
    {
        NetworkObject obj = Instantiate(dummySystem, Vector3.zero, Quaternion.identity);
        Spawn(obj);
    }
}
