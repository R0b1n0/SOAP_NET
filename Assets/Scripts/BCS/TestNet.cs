using FishNet.Object.Prediction;
using FishNet.Transporting;
using FishNet.Utility.Template;
using UnityEngine;

public class TestNet : TickNetworkBehaviour
{
    
    private void Awake()
    {
        SetTickCallbacks(TickCallback.Tick | TickCallback.PostTick);
    }
    public override void OnStartClient()
    {
        base.OnStartClient();
        Debug.Log("Started client");
        GiveOwnership(LocalConnection);
    }
    public override void OnStartServer()
    {
        base.OnStartServer();
        Debug.Log("Started server ");
    }

    /*--------------------------------------Replicate--------------------------------------*/
    protected override void TimeManager_OnTick()
    {
        Debug.Log($"IsOwner={IsOwner} IsServerStarted={IsServerStarted} IsClientStarted={IsClientStarted}");
        if (IsOwner)
            Replicate(new TestInputs(69));
        else 
            Replicate(default(TestInputs));
    }
    [Replicate]
    private void Replicate(TestInputs inputs, ReplicateState state = ReplicateState.Invalid, Channel channel = Channel.Unreliable)
    {
        Debug.Log($"replicated {inputs.value}");
    }
    /*--------------------------------------Reconcile--------------------------------------*/
    protected override void TimeManager_OnPostTick()
    {
        CreateReconcile();
    }
    public override void CreateReconcile()
    {
        Reconcile(new TestCommand(69));
    }
    [Reconcile]
    private void Reconcile(TestCommand command, Channel channel = Channel.Unreliable)
    {
        Debug.Log($"reconciled {command.value}");
    }
}


public struct TestInputs : IReplicateData
{
    private uint tick;
    public int value;

    public TestInputs(int value) : this()
    {
        this.value = value;
    }

    public void Dispose() { }
    public readonly uint GetTick() { return tick; }
    public void SetTick(uint value) { tick = value; }
}
public struct TestCommand : IReconcileData
{
    private uint tick;

    public int value;

    public TestCommand(int value) : this()
    {
        this.value = value;
    }

    public void Dispose() { }
    public readonly uint GetTick() { return tick; }
    public void SetTick(uint value) { tick = value; }
}