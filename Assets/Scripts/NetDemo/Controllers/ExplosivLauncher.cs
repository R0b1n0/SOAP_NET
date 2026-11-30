using FishNet.Object;
using UnityEngine;

public class ExplosivLauncher : NetworkBehaviour
{
    [SerializeField] NetworkObject grenade;

    private void Update()
    {
        if (!IsOwner)
            return;

        if (Input.GetKeyDown(KeyCode.K))
        {
            ThrowGrenade();
        }
    }

    //Called only on the server
    [ServerRpc]
    private void ThrowGrenade()
    {
        NetworkObject obj = Instantiate(grenade, transform.position + transform.forward, Quaternion.identity);
        //Passing Owner make the client the owner of the spawned grenade
        Spawn(obj, Owner);
    }
}
