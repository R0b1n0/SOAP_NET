using FishNet.Broadcast;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInputComp : Component
{
    private Dictionary<uint, PlayerInputSnapShot> tickBuffer = new Dictionary<uint, PlayerInputSnapShot>();
    private List<PlayerInput> frameBuffer = new List<PlayerInput>(); 

    public PlayerInput GetFrameInput()
    {
        if (frameBuffer.Count == 0)
            return default(PlayerInput);

        return frameBuffer[frameBuffer.Count - 1];
    }
    public void AddToFrameBuffer(PlayerInput frameInput)
    {
        frameBuffer.Add(frameInput);
    }
    public void ClearFrameBuffer()
    {
        string msg = string.Empty;
        foreach (PlayerInput input in frameBuffer)
        {
            msg += input.direction.ToString();
        }
        Debug.Log(msg);

        frameBuffer.Clear();
    }

    public void TakeSnapShot()
    {
        AddSnapShot(Connection.localClient.LocalTick, new PlayerInputSnapShot(Connection.localClient.DeltaTick, frameBuffer));
    }
    public void AddSnapShot(uint tick, PlayerInputSnapShot snap )
    {
        if (!tickBuffer.ContainsKey(tick))
        {
            tickBuffer.Add(tick, snap);
        }
    }
    public bool TryGetSnapshot(uint tick, out PlayerInputSnapShot snapshot)
    {
        if (tickBuffer.TryGetValue(tick, out PlayerInputSnapShot snap))
        {
            snapshot = snap; 
            return true;
        }
        
        snapshot = default(PlayerInputSnapShot);
        return false;
    }
}

public struct PlayerInputSnapShot : IBroadcast
{
    public double tickDuration;
    public List<PlayerInput> tickBuffer;
    public PlayerInputSnapShot (double tickDuration, List<PlayerInput> data)
    {
        this.tickDuration = tickDuration;
        this.tickBuffer = data != null ? data : new List<PlayerInput>();
    }
}

public struct PlayerInput
{
    public float dt;
    public Vector2 direction;
}