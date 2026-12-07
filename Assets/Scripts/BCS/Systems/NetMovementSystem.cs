using FishNet;
using FishNet.Broadcast;
using FishNet.Connection;
using FishNet.Transporting;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class NetMovementSystem : ECS.NetSystem
{
    private uint lastReceivedPackageTick;

    public NetMovementSystem()
    {
        Main inputs = new Main();

        inputs.Test.Interact.performed += Test;
        InstanceFinder.ServerManager.RegisterBroadcast<MovementInputs>(OnMovementBroadReceived);
        InstanceFinder.ClientManager.RegisterBroadcast<MovementReconcile>(OnReceivedReconcile);
    }
    ~NetMovementSystem()
    {
        InstanceFinder.ServerManager.UnregisterBroadcast<MovementInputs>(OnMovementBroadReceived);
        InstanceFinder.ClientManager.UnregisterBroadcast<MovementReconcile>(OnReceivedReconcile);
    }

    private void Test(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("Jump!");
        }
    }

    public override void UpdateController(float dt)
    {
        //World simulation will smooth the movement :D
        SimulateLocal(dt);
    }

    /*--------------------------------------Replicate--------------------------------------*/
    public override void OnTick()
    {
        if (Connection.IsClientOnly)
        {
            //Send inputs for current tick
            MovementInputs package = new MovementInputs();
            package.tick = Connection.localClient.LocalTick;

            World.Instance.ExecuteCommand((ComponentHolder comps) =>
            {
                if (comps.TryGetComponent(out NetObjectComp netObj) &&
                    netObj.netObject.OwnerId == Connection.localClient.OwnerId &&
                    comps.TryGetComponent(out PlayerInputComp inputComp) &&
                    comps.TryGetComponent(out TransformComp transComp))
                {
                    transComp.TakeSnapshot();
                    inputComp.TakeSnapShot();
                    inputComp.TryGetSnapshot(Connection.localClient.LocalTick, out PlayerInputSnapShot snap);
                    package.snap = snap;
                }
            });
            InstanceFinder.ClientManager.Broadcast(package);
        }
    }

    public void OnMovementBroadReceived(NetworkConnection conn, MovementInputs msg, Channel channel)
    {
        //Handle inputs on server side
        World.Instance.ExecuteCommand((ComponentHolder comps) =>
        {
            if (comps.TryGetComponent(out NetObjectComp netObj) &&
                netObj.netObject.OwnerId == conn.ClientId &&
                comps.TryGetComponent(out PlayerInputComp inputComp) &&
                comps.TryGetComponent(out TransformComp tr))
            {
                /*string log = "";
                foreach (var comp in msg.snap.tickBuffer)
                {
                    log += comp.direction.ToString();
                }
                Debug.Log($"inputs received {log}");*/

                inputComp.AddSnapShot(msg.tick, msg.snap);
            }
        });
        lastReceivedPackageTick = msg.tick;
    }

    private void SimulateLocal(float dt)
    {
        World.Instance.ExecuteCommand((ComponentHolder comps) =>
        {
            if (comps.TryGetComponent(out TransformComp transformComp) &&
                transformComp.transform != null &&
                comps.TryGetComponent(out PlayerInputComp input) &&
                comps.TryGetComponent(out SpeedComp speed))
            {
                Simulate(input.GetFrameInput().dt, transformComp.transform, input.GetFrameInput(), speed.GetSpeed());
            }
        });
    }
    private void Simulate(float dt, Transform trans, PlayerInput inputs, float speed)
    {
        Vector3 dir = new Vector3(inputs.direction.x, 0, inputs.direction.y);
        trans.position += dir * dt * speed;
    }

    public override void OnPostTick()
    {
        if (Connection.IsServer)
        {
            MovementReconcile reconcileData = new MovementReconcile(lastReceivedPackageTick);
            World.Instance.ExecuteCommand((ComponentHolder comps) =>
            {
                if (comps.TryGetComponent(out NetObjectComp netObj) &&
                    comps.TryGetComponent(out TransformComp transformComp) &&
                    transformComp.transform != null && 
                    comps.TryGetComponent(out PlayerInputComp inputs) &&
                    comps.TryGetComponent(out SpeedComp speed))
                {
                    if (inputs.TryGetSnapshot(lastReceivedPackageTick, out PlayerInputSnapShot snap) && snap.tickBuffer != null)
                    {
                        foreach (PlayerInput input in snap.tickBuffer)
                        {
                            Simulate(input.dt, transformComp.transform, input, speed.GetSpeed());
                        }
                    }

                    reconcileData.clientPos.Add(new Movement(netObj.netObject.OwnerId, transformComp.transform.position));
                }
            });

            //InstanceFinder.ServerManager.Broadcast(reconcileData);
        }
        else if (Connection.IsClientOnly)
        {
            World.Instance.ExecuteCommand((ComponentHolder comps) =>
            {
                if (comps.TryGetComponent(out PlayerInputComp inputs))
                {
                    inputs.ClearFrameBuffer();
                }
            });
        }
    }

    private void OnReceivedReconcile(MovementReconcile msg, Channel channel)
    {
        if (Connection.IsClientOnly)
        {
            World.Instance.ExecuteCommand((ComponentHolder comps) =>
            {
                if (comps.TryGetComponent(out TransformComp transformComp) &&
                comps.TryGetComponent(out NetObjectComp net) &&
                comps.TryGetComponent(out PlayerInputComp inputs))
                {
                    foreach (Movement item in msg.clientPos)
                    {
                        if (item.netId == net.netObject.OwnerId)
                        {
                            if (Connection.IsClientOnly && net.netObject.OwnerId == Connection.localClient.OwnerId)
                            {
                                if (transformComp.TryGetPosForTick(msg.tick, out Vector3 predicatedPos))
                                {
                                    //Debug.Log($"Processed pos was {predicatedPos}, server estimated {item.serverPos}, for tick {msg.tick}, are equal {predicatedPos == item.serverPos}");
                                    return;
                                    if ((item.serverPos - predicatedPos).magnitude > 0.1f)
                                    {
                                        //Debug.Log("Reconciling");
                                        transformComp.transform.position = item.serverPos;
                                        uint i = msg.tick;
                                        while (i < Connection.localClient.LocalTick)
                                        {
                                            //Re apply inputs from tick i 
                                            if (inputs.TryGetSnapshot(i, out PlayerInputSnapShot snap))
                                            {
                                                //Simulate((float)snap.tickDuration, transformComp.transform, snap.data, 5);
                                            }
                                            i++;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                //BruteApply
                                transformComp.transform.position = item.serverPos;
                            }
                            break;
                        }
                    }
                }
            });
        }
    }
}

public struct MovementInputs : IBroadcast
{
    public uint tick;
    public PlayerInputSnapShot snap;
}
public struct MovementReconcile : IBroadcast
{
    public uint tick;
    public List<Movement> clientPos;

    public MovementReconcile(uint tick)
    {
        this.tick = tick;
        clientPos = new List<Movement>();
    }
}
public struct Movement : IBroadcast
{
    public int netId;
    public Vector3 serverPos;
    public Movement(int netId, Vector3 serverPos)
    {
        this.netId = netId;
        this.serverPos = serverPos;
    }
}