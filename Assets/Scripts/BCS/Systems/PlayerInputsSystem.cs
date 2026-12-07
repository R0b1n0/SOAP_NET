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
                PlayerInput frameInput = new PlayerInput();

                frameInput.dt = dt;

                //Save inputs in the component
                if (Input.GetKey(KeyCode.UpArrow))
                {
                    frameInput.direction.y = 1;
                }
                if (Input.GetKey(KeyCode.DownArrow))
                {
                    frameInput.direction.y = -1;
                }
                if (Input.GetKey(KeyCode.LeftArrow))
                {
                    frameInput.direction.x = -1;
                }
                if (Input.GetKey(KeyCode.RightArrow))
                {
                    frameInput.direction.x = 1;
                }

                comp.AddToFrameBuffer(frameInput);
            }
        });
    }
}
