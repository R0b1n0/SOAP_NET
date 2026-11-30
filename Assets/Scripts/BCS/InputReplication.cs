using FishNet.Object.Prediction;
using FishNet.Transporting;
using FishNet.Utility.Template;
using System.Collections.Generic;
using UnityEngine;

public class InputReplication : TickNetworkBehaviour
{
    private void Awake()
    {
        SetTickCallbacks(TickCallback.Tick | TickCallback.PostTick);
    }

    /*--------------------------------------Replicate--------------------------------------*/
    protected override void TimeManager_OnTick()
    {
        if (IsOwner)
        {
            World.Instance.ExecuteCommand((ComponentHolder comps) =>
            {
                if (comps.TryGetComponent(out PlayerInputComp inputsComp) &&
                    comps.TryGetComponent(out NetObjectComp net) && net.netObject.OwnerId == LocalConnection.ClientId)
                {
                    Replicate(default(InputReplicate));
                    //Replicate(new InputReplicate(inputsComp.direction, net.netObject.OwnerId));
                    //Debug.Log($"Sent inputs to server for {net.netObject.OwnerId} ");
                }
            });
        }
        else
        {
            Replicate(default(InputReplicate));
        }
    }
    [Replicate]
    private void Replicate(InputReplicate inputs, ReplicateState state = ReplicateState.Invalid, Channel channel = Channel.Unreliable)
    {
        if (NetworkManager.IsServerStarted)
        {
            //Process the movement
            World.Instance.ExecuteCommand((ComponentHolder comps) =>
            {
                if (comps.TryGetComponent(out PlayerInputComp inputsComp) &&
                    comps.TryGetComponent(out NetObjectComp net) && net.netObject.OwnerId == OwnerId)
                {
                    Debug.Log($"apply inputs to entity {net.netObject.OwnerId} ");
                    //inputsComp.direction = inputs.value;
                }
            });
        }

        //No need to do anything on client side, systems are already moving the player.
    }
    /*--------------------------------------Reconcile--------------------------------------*/
    protected override void TimeManager_OnPostTick()
    {
        CreateReconcile();
    }
    public override void CreateReconcile()
    {
        InputReconcile reconcile = new InputReconcile(0);

        World.Instance.ExecuteCommand((ComponentHolder comps) =>
        {
            if (comps.TryGetComponent(out NetObjectComp net) &&
                comps.TryGetComponent(out TransformComp trans))
            {
                reconcile.AddElement(net.netObject.OwnerId, trans.transform.position);
            }
        });
        Reconcile(reconcile);
    }
    [Reconcile]
    private void Reconcile(InputReconcile command, Channel channel = Channel.Unreliable)
    {
        World.Instance.ExecuteCommand((ComponentHolder comps) =>
        {
            if (comps.TryGetComponent(out NetObjectComp net) &&
                comps.TryGetComponent(out TransformComp trans))
            {
                for (int i = 0; i < command.netId.Count; i++)
                {
                    if (net.netObject.OwnerId == command.netId[i])
                    {
                        trans.transform.position = command.pos[i];
                        return;
                    }
                }
            }
        });
        Debug.Log("processed reconsiled Data");
    }
}

public struct InputReplicate : IReplicateData
{
    private uint tick;
    public Vector2 value;

    public InputReplicate(Vector2 value, int entityId) : this()
    {
        this.value = value;
    }

    public void Dispose() { }
    public readonly uint GetTick() { return tick; }
    public void SetTick(uint value) { tick = value; }
}
public struct InputReconcile : IReconcileData
{
    private uint tick;

    public List<int> netId;
    public List<Vector3> pos;

    public InputReconcile(int _) : this()
    {
        netId = new List<int>();
        pos = new List<Vector3>();
    }

    public void AddElement(int id, Vector3 position)
    {
        if (netId.Contains(id))
            return;

        netId.Add(id);
        pos.Add(position);
    }

    public void Dispose() { }
    public readonly uint GetTick() { return tick; }
    public void SetTick(uint value) { tick = value; }
}