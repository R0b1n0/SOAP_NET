using FishNet.Object.Prediction;
using FishNet.Transporting;
using FishNet.Utility.Template;
using GameKit.Dependencies.Utilities;
using UnityEngine;

/// <summary>
/// Physic based character controller with replication, prediction and reconcilliation.
/// </summary>

public class NetRBController : TickNetworkBehaviour
{
    [Header("Parameters")]
    [SerializeField] float characterSpeed;
    [SerializeField] float maxSpeed;

    private Rigidbody rb;
    private PredictionRigidbody prb = new PredictionRigidbody();

    private Vector2 directionInput;

    public float stamina {  get; private set; }
    private float maxStamina = 10;

    public static NetRBController LocalController { get => localController; }
    private static NetRBController localController;

    private void Awake()
    {
        SetTickCallbacks(TickCallback.Tick | TickCallback.PostTick);
        rb = GetComponent<Rigidbody>();
        prb = ObjectCaches<PredictionRigidbody>.Retrieve();
        prb.Initialize(rb);
        stamina = maxStamina;
    }
    private void OnDestroy()
    {
        ObjectCaches<PredictionRigidbody>.StoreAndDefault(ref prb);
    }

    public override void OnStartNetwork()
    {
        if (Owner.IsLocalClient)
            localController = this;
    }

    private void Update()
    {
        if (!IsOwner)
            return;

        //Register the user inputs if you own the object 
        directionInput = Vector2.zero;
        if (Input.GetKey(KeyCode.UpArrow))
        {
            directionInput.y = 1;
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            directionInput.y = -1;
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            directionInput.x = -1;
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            directionInput.x = 1;
        }
    }

    //Replicate and Reconcile are the fishnet solution for Client side prediction and Server reconciliation

    /*--------------------------------------Replicate--------------------------------------*/
    protected override void TimeManager_OnTick()
    {
        if (IsOwner)
        {
            //Send your inputs to the server
            NetMovementInput package = new NetMovementInput(directionInput);
            //Debug.Log($"Sent {package.movementInput}");
            Replicate(package);
        }
        else
        {
            //Docs says you must call replicate with default parameters if you ain't the owner
            Replicate(default(NetMovementInput));
        }
    }
    [Replicate]
    private void Replicate(NetMovementInput inputs, ReplicateState state = ReplicateState.Invalid, Channel channel = Channel.Unreliable)
    {
        //Replicate is called on both client and server.
        //On client side, replicate is only called where IsOwner is true !!!!!!
        //So that's where we're doing the client side prediction
        //THIS DOESN'T MEAN THE SMOOTHING IS DONE HERE
        //It's done by fishnet's smoothing component
        Simulate(inputs.movementInput);
        //Debug.Log($"Applied {inputs.movementInput}");

    }
    private void Simulate(Vector2 input)
    {
        if (prb.Rigidbody.linearVelocity != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(new Vector3(prb.Rigidbody.linearVelocity.x, 0, prb.Rigidbody.linearVelocity.z).normalized, Vector3.up);

        float dt = (float)TimeManager.TickDelta;

        if (input != Vector2.zero)
            stamina = Mathf.Max(stamina - dt, 0);
        else
            stamina = Mathf.Min( stamina + dt, maxStamina);

        if (stamina > 0)
        {
            prb.AddForce(new Vector3(input.x, 0, input.y) * characterSpeed);
            prb.Simulate();
        }
    }

    /*--------------------------------------Reconcile--------------------------------------*/
    protected override void TimeManager_OnPostTick()
    {
        //Fishnet forces us to use the CreateReconcile method
        //Surely there's a good reason for it
        CreateReconcile();
    }
    public override void CreateReconcile()
    {
        Reconcile(new NetMovementCommand(prb,stamina));
    }
    [Reconcile]
    private void Reconcile(NetMovementCommand command, Channel channel = Channel.Unreliable)
    {
        //Fishnet will automatically replay all the inputs from this point of time
        //Kinda weird tho, we usually replay the inputs ONLY if there's a delta between predicated state and server state :/
        stamina = command.stamina;
        prb.Reconcile(command.prb);
        Debug.Log("reonciled ");
    }
}

public struct NetMovementInput : IReplicateData
{
    private uint tick; 
    public Vector2 movementInput;

    public NetMovementInput(Vector2 movementInput) : this ()
    {
        this.movementInput = movementInput;
    }

    public void Dispose() { }
    public readonly uint GetTick() { return tick; }
    public void SetTick(uint value) { tick = value; }
}
public struct NetMovementCommand : IReconcileData
{
    private uint tick;

    public PredictionRigidbody prb;
    public float stamina; 

    public NetMovementCommand (PredictionRigidbody predictedRigidBody, float stamina) : this ()
    {
        prb = predictedRigidBody;
        this.stamina = stamina;
    }

    public void Dispose() { }
    public readonly uint GetTick() { return tick; }
    public void SetTick(uint value) { tick = value; }
}