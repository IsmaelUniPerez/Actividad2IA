namespace AI26.BehaviorTree
{
    public abstract class ConditionTask : Task
    {
        protected BossScriptHub boss;

        public ConditionTask(BossScriptHub _boss)
        {
            boss = _boss;
        }
    }
}