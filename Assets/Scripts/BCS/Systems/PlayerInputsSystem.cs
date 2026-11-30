using UnityEngine;

public class PlayerInputsSystem : ECS.System
{
    public PlayerInputsSystem() { }
    public override void UpdateController(float dt)
    {
        World.Instance.ExecuteCommand((ComponentHolder comps) =>
        {
            if (comps.TryGetComponent(out PlayerInputComp comp) &&
                comps.TryGetComponent(out NetObjectComp netObj) &&
                netObj.netObject.IsOwner)
            {
                comp.direction = Vector2.zero;
                //Save inputs in the component
                if (Input.GetKey(KeyCode.UpArrow))
                {
                    comp.direction.y = 1;
                }
                if (Input.GetKey(KeyCode.DownArrow))
                {
                    comp.direction.y = -1;
                }
                if (Input.GetKey(KeyCode.LeftArrow))
                {
                    comp.direction.x = -1;
                }
                if (Input.GetKey(KeyCode.RightArrow))
                {
                    comp.direction.x = 1;
                }
            }
        });
    }
}
