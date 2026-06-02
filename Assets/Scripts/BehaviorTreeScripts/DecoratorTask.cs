namespace AI26.BehaviorTree
{
    public abstract class DecoratorTask : Task
    {
        protected BossScriptHub boss;

        protected Task child;
        public DecoratorTask(BossScriptHub _boss, Task _child)
        {
            boss = _boss;
            child = _child;
        }
    }
}