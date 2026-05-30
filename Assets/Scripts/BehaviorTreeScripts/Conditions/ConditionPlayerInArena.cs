namespace AI26.BehaviorTree
{
    public class ConditionPlayerInArea : ConditionTask
    {
        public ConditionPlayerInArea(BossScriptHub _boss) : base(_boss) { }

        public override bool Run()
        {
            if (boss.senses.isPlayerInArea)
            {
                return true;
            }

            return false;
        }
    }
}