using FishNet.Object;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class NetColorSetter : NetworkBehaviour
{
    [SerializeField] Color ownerColor;
    [SerializeField] Color otherColor;
    
    private MeshRenderer meshRend;

    private void Awake()
    {
        meshRend = GetComponent<MeshRenderer>();
    }

    public override void OnStartNetwork()
    {
        base.OnStartNetwork();

        //Depending on the owner, change the color of the character
        meshRend.material.color = Owner.IsLocalClient ? ownerColor : otherColor;
    }
}