using FishNet.Object.Prediction;
using FishNet.Utility.Template;
using UnityEngine;

public class NetTransController : TickNetworkBehaviour
{
    private NetTransMovementInputs inputs;

    private void Awake()
    {
        SetTickCallbacks(TickCallback.Tick);
    }

    private void Update()
    {
        if (!IsOwner)
        {
            inputs.direction = Vector2.zero;
            if (Input.GetKey(KeyCode.UpArrow))
            {
                inputs.direction.y = 1;
            }
            if (Input.GetKey(KeyCode.DownArrow))
            {
                inputs.direction.y = -1;
            }
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                inputs.direction.x = -1;
            }
            if (Input.GetKey(KeyCode.RightArrow))
            {
                inputs.direction.x = 1;
            }

            inputs.sprint = false;
            if (Input.GetKey(KeyCode.LeftShift))
            {
                inputs.sprint = true;
            }
        }
    }

    protected override void TimeManager_OnTick()
    {
        base.TimeManager_OnTick();
    }

}

public struct NetTransMovementInputs : IReplicateData
{
    public Vector2 direction;
    public bool sprint;

    public NetTransMovementInputs(Vector2 direction, bool sprint) : this()
    {
        this.direction = direction;
        this.sprint = sprint;
    }

    private uint tick;
    public void Dispose() { }
    public readonly uint GetTick() { return tick; }
    public void SetTick(uint value) { tick = value; }

}