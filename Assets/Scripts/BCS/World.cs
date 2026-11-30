using System.Collections.Generic;
using UnityEngine;

public class World : MonoBehaviour
{
    public static World Instance;
    public ECS.SystemHolder controllers { get; private set; }
    public Dictionary<int, ComponentHolder> components = new Dictionary<int, ComponentHolder>();

    private int availableId = 0;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(this);

        controllers = new ECS.SystemHolder();
    }
    void Update()
    {
        controllers.UpdateControllers(Time.deltaTime);
    }
    private void OnDestroy()
    {
        controllers.DestroyAll();
    }

    public int GetAvailableId()
    {
        return availableId++;
    }
    public void RegisterEntity(int id)
    {
        components.Add(id, new ComponentHolder());
    }

    public bool TryGetEntityComps(int entityId, out ComponentHolder compHolder)
    {
        if (components.ContainsKey(entityId))
        {
            compHolder = components[entityId];
            return true;
        }
        else
        {
            compHolder= null;
            return false;
        }
    }

    /// <summary>
    /// Execute the given delegate for all entities
    /// </summary>
    /// <param name="command"></param>
    public void ExecuteCommand(Command command)
    {
        foreach (var component in components)
        {
            command(component.Value);
        }
    }
}
public delegate void Command(ComponentHolder comps);
