using System;
using System.Collections.Generic;

namespace ECS
{
    public class SystemHolder
    {
        private Dictionary<Type, ECS.System> controllers = new Dictionary<Type, ECS.System>();

        public void AddController(ECS.System ctrl)
        {
            if (!controllers.ContainsKey(ctrl.GetType())) 
                controllers.Add(ctrl.GetType(), ctrl);
        }
        public void RemoveController<T>() where T : ECS.System
        {
            controllers.Remove(typeof(T));
        }
        public void RemoveController(ECS.System ctrl)
        {
            controllers.Remove(ctrl.GetType());
        }

        public void UpdateControllers(float dt)
        {
            foreach (ECS.System controller in controllers.Values)
            {
                controller.UpdateController(dt);
            }
        }
        public void DestroyAll()
        {
            foreach (ECS.System controller in controllers.Values)
            {
                controller.Dispose();
            }
            controllers.Clear();
        }
    }

}