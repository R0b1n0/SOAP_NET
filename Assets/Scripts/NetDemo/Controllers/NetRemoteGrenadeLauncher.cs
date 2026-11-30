using UnityEngine;
using FishNet.Object;

//Exemple of how to spawn an object that is still owned by the client who spawned it

public class NetRemoteGrenadeLauncher : NetworkBehaviour
{
    [SerializeField] NetRemoteGrenade remoteGrenade;

    int spawnCount = 0;
    NetRemoteGrenade remoteGrenadeInstance;

    private void Update()
    {
        if (!IsOwner) 
            return;

        if (Input.GetKeyDown(KeyCode.Q))
        {
            SpawnRemoteNade();
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            Detonate();
        }
    }

    [ServerRpc]
    private void SpawnRemoteNade()  
    {
        if (spawnCount == 0)
        {
            NetworkObject spawnedNade = Instantiate(remoteGrenade, transform.position + transform.forward, Quaternion.identity);
            Spawn(spawnedNade);
            remoteGrenadeInstance = spawnedNade.GetComponent<NetRemoteGrenade>();
            spawnCount++;
        }
    }
    [ServerRpc]
    private void Detonate()
    {
        if (remoteGrenadeInstance != null)
        {
            remoteGrenadeInstance.Detonate();
            remoteGrenadeInstance = null;
            spawnCount--;
        }
    }
}
