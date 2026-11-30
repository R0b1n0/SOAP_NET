using FishNet.Object;

public class NetObjectComp : Component
{
    public NetworkObject netObject;

    public NetObjectComp (NetworkObject netBehaviour)
    {
        this.netObject = netBehaviour;
    }
}
