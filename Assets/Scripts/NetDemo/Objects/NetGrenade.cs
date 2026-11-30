using FishNet.Object;
using UnityEngine;

public class NetGrenade : NetworkBehaviour
{
    [SerializeField] float explosionDelay;
    [SerializeField] NetworkObject explosionEffect;

    private float lifetime;

    private bool trigerred = false;

    public override void OnStartServer()
    {
        lifetime = explosionDelay;
    }   

    private void Update()
    {
        if (!IsServerInitialized)
            return;

        lifetime -= Time.deltaTime;

        if (lifetime < 0 && !trigerred)
        {
            trigerred = true;
            NetworkObject obj = Instantiate(explosionEffect, transform.position, Quaternion.identity);
            Spawn(obj);
            Despawn();
        }
    }
}
