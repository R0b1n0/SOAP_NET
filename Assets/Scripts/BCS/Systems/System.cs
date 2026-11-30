using System;

namespace ECS
{
    public abstract class System : IDisposable
    {
        public System() { }

        public void Dispose()
        {
            ControllerDispose();
        }

        protected virtual void ControllerDispose() { }

        public abstract void UpdateController(float dt);
    }
}
