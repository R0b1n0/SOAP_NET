namespace ECS
{
    public abstract class NeySystem : ECS.System
    {
        public NeySystem()
        {
            NetWorld.OnTickAction += OnTick;
            NetWorld.OnPostTickAction += OnPostTick;
        }

        protected override void ControllerDispose()
        {
            base.ControllerDispose();
            NetWorld.OnTickAction -= OnTick;
            NetWorld.OnPostTickAction -= OnPostTick;
        }

        public abstract void OnTick();
        public abstract void OnPostTick();
    }
}