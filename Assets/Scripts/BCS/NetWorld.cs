using FishNet.Object;
using FishNet.Utility.Template;
using System;
using UnityEngine;

public class NetWorld : TickNetworkBehaviour
{
    public static NetWorld Instance;

    public static Action OnTickAction;
    public static Action OnPostTickAction;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(this);

        SetTickCallbacks(TickCallback.Tick | TickCallback.PostTick);
    }

    protected override void TimeManager_OnTick()
    {
        OnTickAction?.Invoke();
    }
    protected override void TimeManager_OnPostTick()
    {
        OnPostTickAction?.Invoke();
    }

    public void SpawnNetController<T>() where T : NetController
    {
        GameObject go = new GameObject();
        go.AddComponent<T>();
        SpawnNetControllerFromServ(go);
        //Destroy(go);
    }
    [ServerRpc]
    private void SpawnNetControllerFromServ(GameObject system)
    {
        Debug.Log("created system");
        Spawn(Instantiate(system, Vector3.zero, Quaternion.identity), Owner);
    }
}
