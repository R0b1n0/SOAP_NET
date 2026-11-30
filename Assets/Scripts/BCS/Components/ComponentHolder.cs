using System;
using System.Collections.Generic;

public class ComponentHolder
{
    private Dictionary<Type, Component> components = new Dictionary<Type, Component>();

    public bool TryGetComponent<T>(out T comp) where T : Component
    {
        bool result = components.TryGetValue(typeof(T), out Component component);
        comp = (T)component;

        return result;
    }

    public void AddComponent(Component comp)
    {
        components.TryAdd(comp.GetType(), comp);
    }
    public void AddComponent<T>() where T : Component
    {
        //Activator seems to use reflection
        //We might wanna find another solution
        Component comp = Activator.CreateInstance<T>();
        AddComponent(comp);
    }

    public void RemoveComponent(Component comp)
    {
        components.Remove(comp.GetType());
    }
}
