using UnityEngine;

public class PlayerMovementCtrl : ECS.System
{
    public PlayerMovementCtrl() : base() { }

    public override void UpdateController(float dt)
    {
        World.Instance.ExecuteCommand((ComponentHolder comps) =>
        {
            if (comps.TryGetComponent(out PlayerInputComp inputComp) &&
                comps.TryGetComponent(out TransformComp transformComp) &&
                transformComp.transform != null &&
                comps.TryGetComponent(out SpeedComp speedComp) &&
                comps.TryGetComponent(out NetObjectComp netObj))
            {
                //transformComp.transform.position = transformComp.transform.position + (new Vector3(inputComp.direction.x, 0, inputComp.direction.y).normalized * dt * speedComp.GetSpeed());
            }
        });
    }
}