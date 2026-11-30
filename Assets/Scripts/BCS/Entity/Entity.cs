using UnityEngine;

public class Entity : MonoBehaviour 
{
    public int id {  get; private set; } 

    private void Awake()
    {
        id = World.Instance.GetAvailableId();
        World.Instance.RegisterEntity(id);
    }
}