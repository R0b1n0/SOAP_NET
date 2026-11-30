using FishNet.Object;
using UnityEngine;

public class PlayerBuilder : MonoBehaviour
{
    [SerializeField] Character data;
    [SerializeField] Entity entity;

    private void Start()
    {
        //Add all the mendatory components to the selected entity

        if (World.Instance.TryGetEntityComps(entity.id, out ComponentHolder comps))
        {
            comps.AddComponent<PlayerInputComp>();
            comps.AddComponent(new SpeedComp(5));
            comps.AddComponent(new NetObjectComp(transform.GetComponent<NetworkObject>()));
            comps.AddComponent(new TransformComp(transform));
            comps.AddComponent(new MovementComp());
        }

        World.Instance.controllers.AddController(new PlayerInputsSystem());
        World.Instance.controllers.AddController(new NetMovementSystem());
        //World.Instance.controllers.AddController(new PlayerMovementCtrl());
    }
}