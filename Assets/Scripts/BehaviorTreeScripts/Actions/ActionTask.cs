namespace AI26.BehaviorTree
{
    public abstract class ActionTask : Task
    {
        protected BossScriptHub boss;

        public ActionTask(BossScriptHub _boss)
        {
            boss = _boss;
        }
    }
}