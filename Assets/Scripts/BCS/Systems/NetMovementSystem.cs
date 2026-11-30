using FishNet;
using FishNet.Broadcast;
using FishNet.Connection;
using FishNet.Transporting;
using GameKit.Dependencies.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;

public class NetMovementSystem : ECS.NeySystem
{
    private uint lastReceivedPackageTick;

    private List<uint> packageTicks = new List<uint>();

    public NetMovementSystem()
    {
        InstanceFinder.ServerManager.RegisterBroadcast<MovementInputs>(OnMovementBroadcast);
        InstanceFinder.ClientManager.RegisterBroadcast<MovementReconcile>(OnReceivedReconcile);
    }
    ~NetMovementSystem()
    {
        InstanceFinder.ServerManager.UnregisterBroadcast<MovementInputs>(OnMovementBroadcast);
        InstanceFinder.ClientManager.UnregisterBroadcast<MovementReconcile>(OnReceivedReconcile);
    }

    public override void UpdateController(float dt)
    {
        //World simulation will smooth the shit out of this movement :D
        Simulate(dt);
    }

    /*--------------------------------------Replicate--------------------------------------*/
    public override void OnTick()
    {
        if (Client.IsClientOnly)
        {
            MovementInputs package = new MovementInputs();
            package.tick = Client.localClient.LocalTick;

            World.Instance.ExecuteCommand((ComponentHolder comps) =>
            {
                if (comps.TryGetComponent(out NetObjectComp netObj) &&
                    netObj.netObject.OwnerId == Client.localClient.OwnerId &&
                    comps.TryGetComponent(out PlayerInputComp inputComp))
                {
                    package.direction = inputComp.direction;
                }
            });

            InstanceFinder.ClientManager.Broadcast(package);
        }
    }

    public void OnMovementBroadcast(NetworkConnection conn, MovementInputs msg, Channel channel)
    {
        //Apply inputs on server side :D
        World.Instance.ExecuteCommand((ComponentHolder comps) =>
        {
            if (comps.TryGetComponent(out NetObjectComp netObj) &&
                netObj.netObject.OwnerId == conn.ClientId &&
                comps.TryGetComponent(out PlayerInputComp inputComp))
            {
                inputComp.direction = msg.direction;
            }
        });

        lastReceivedPackageTick = msg.tick;
        packageTicks.Add(msg.tick);
    }

    private void Simulate(float dt)
    {
        World.Instance.ExecuteCommand((ComponentHolder comps) =>
        {
            if (comps.TryGetComponent(out TransformComp transformComp) &&
                transformComp.transform != null &&
                comps.TryGetComponent(out PlayerInputComp input) &&
                comps.TryGetComponent(out SpeedComp speed))
            {
                Vector3 dir = new Vector3(input.direction.x, 0, input.direction.y);

                transformComp.transform.position += dir * Time.deltaTime * speed.GetSpeed();
            }
        });
    }

    private void OnReceivedReconcile(MovementReconcile msg, Channel channel)
    {
        if (Client.IsClientOnly)
        {
            World.Instance.ExecuteCommand((ComponentHolder comps) =>
            {
                if (comps.TryGetComponent(out TransformComp transformComp) &&
                comps.TryGetComponent(out NetObjectComp net))
                {
                    foreach (var item in msg.clientPos)
                    {
                        if (item.netId == net.netObject.OwnerId)
                        {
                            if (Client.server == null && net.netObject.OwnerId == Client.localClient.OwnerId)
                            {
                                //Reconcile
                                if ((item.serverPos - transformComp.transform.position).magnitude > 0.5f)
                                    transformComp.transform.position = item.serverPos;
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

    public override void OnPostTick()
    {
        if (Client.IsServer)
        {
            MovementReconcile reconcileData = new MovementReconcile(lastReceivedPackageTick);

            World.Instance.ExecuteCommand((ComponentHolder comps) =>
            {
                if (comps.TryGetComponent(out NetObjectComp netObj) &&
                    comps.TryGetComponent(out TransformComp transformComp) &&
                    transformComp.transform != null)
                {
                    reconcileData.clientPos.Add(new Movement(netObj.netObject.OwnerId, transformComp.transform.position));
                }
            });

            InstanceFinder.ServerManager.Broadcast(reconcileData);
        }
    }
}

public struct MovementInputs : IBroadcast
{
    public uint tick;
    public Vector2 direction;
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

[Serializable]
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