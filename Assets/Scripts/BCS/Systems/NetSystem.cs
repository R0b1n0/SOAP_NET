namespace ECS
{
    public abstract class NetSystem : ECS.System
    {
        public NetSystem()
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