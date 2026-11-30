using UnityEngine;
using FishNet.Object;

public class RemoteGrenade : NetworkBehaviour
{
    private float vfxDuration;
    private float lifeTime;


    private void Awake()
    {
        vfxDuration = gameObject.GetComponent<ParticleSystem>().main.duration;
    }

    private void Update()
    {
        if (!IsServerInitialized)
            return;

        lifeTime += Time.deltaTime;
        if (lifeTime > vfxDuration)
        {
            Despawn();
        }
    }
}
