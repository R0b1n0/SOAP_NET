using System.Collections.Generic;
using UnityEditor.PackageManager;
using UnityEngine;

public class TransformComp : Component
{
    public Transform transform;
    private Dictionary<uint, Vector3> posBuffer = new Dictionary<uint, Vector3>();

    public TransformComp(Transform transform)
    {
        this.transform = transform;
    }

    public bool TryGetPosForTick(uint tick, out Vector3 pos)
    {
        if (posBuffer.TryGetValue(tick, out Vector3 value))
        {
            pos = value;
            return true;
        }
        pos = default(Vector3);
        return false;
    }
    public void TakeSnapshot()
    {
        uint tick = Connection.localClient.LocalTick;
        if (!posBuffer.ContainsKey(tick)) 
            posBuffer.Add(tick, transform.position);
    }
}