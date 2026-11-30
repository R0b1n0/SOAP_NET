using FishNet.Object;
using UnityEngine;

public class NetRemoteGrenade : NetworkBehaviour
{
    [SerializeField] NetworkObject explosionEffect;
    public void Detonate()
    {
        NetworkObject obj = Instantiate(explosionEffect, transform.position, Quaternion.identity);
        Spawn(obj);
        Despawn();
    }
}
