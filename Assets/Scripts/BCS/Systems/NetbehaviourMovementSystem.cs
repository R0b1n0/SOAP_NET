using FishNet.Object.Prediction;
using FishNet.Transporting;
using FishNet.Utility.Template;
using UnityEngine;

public abstract class NetController : TickNetworkBehaviour
{

}

public class NetbehaviourMovementSystem : NetController
{
    private void Awake()
    {
        SetTickCallbacks(TickCallback.Tick | TickCallback.PostTick);
    }
    protected override void TimeManager_OnTick()
    {
        Debug.Log("This fucking system EXIST!!!!");

        World.Instance.ExecuteCommand( (ComponentHolder comps) =>
        {
            if (comps.TryGetComponent(out PlayerInputComp inputComp) && 
            comps.TryGetComponent(out NetObjectComp netObj) )
            {
                if(netObj.netObject.IsOwner)
                {
                    //NetECSMvtInputs package = new NetECSMvtInputs(inputComp.direction, netObj.netObject.OwnerId);
                    NetECSMvtInputs package = new NetECSMvtInputs();
                    Debug.Log($"Sent {package.movementInput}");
                    Replicate(package);
                }
                else
                {
                    Replicate(default(NetECSMvtInputs));
                }
            }
        });
    }

    [Replicate]
    private void Replicate(NetECSMvtInputs inputs, ReplicateState state = ReplicateState.Invalid, Channel channel = Channel.Unreliable)
    {
        Debug.Log("replicate");
        World.Instance.ExecuteCommand((ComponentHolder comps) =>
        {
            if (comps.TryGetComponent(out TransformComp transformComp) &&
                transformComp.transform != null &&
                comps.TryGetComponent(out SpeedComp speedComp))
            {
                Debug.Log($"applied {inputs.movementInput}");
                float dt = (float)TimeManager.TickDelta;
                transformComp.transform.position = transformComp.transform.position + (new Vector3(inputs.movementInput.x, 0, inputs.movementInput.y).normalized * dt * speedComp.GetSpeed());
            }
        });
    }

    /*--------------------------------------Reconcile--------------------------------------*/
    protected override void TimeManager_OnPostTick()
    {
        CreateReconcile();
    }
    public override void CreateReconcile()
    {
        Reconcile(new NetECMvtCommand(69));
    }
    [Reconcile]
    private void Reconcile(NetECMvtCommand command, Channel channel = Channel.Unreliable)
    {
        Debug.Log($"Reconciled {command.bite}");
    }
}

public struct NetECSMvtInputs : IReplicateData
{
    private uint tick;
    public Vector2 movementInput;
    public int netId;

    public NetECSMvtInputs(Vector2 movementInput, int netId) : this()
    {
        this.movementInput = movementInput;
        this.netId = netId;
    }

    public void Dispose() { }
    public readonly uint GetTick() { return tick; }
    public void SetTick(uint value) { tick = value; }
}

public struct NetECMvtCommand : IReconcileData
{
    private uint tick;

    public int bite;

    public NetECMvtCommand(int bite) : this()
    {
        this.bite = bite;
    }

    public void Dispose() { }
    public readonly uint GetTick() { return tick; }
    public void SetTick(uint value) { tick = value; }
}