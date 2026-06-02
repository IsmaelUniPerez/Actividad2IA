namespace AI26.BehaviorTree
{
    public class ConditionUnderAttack : ConditionTask
    {
        public ConditionUnderAttack(BossScriptHub _boss) : base(_boss) { }

        public override bool Run()
        {
            return boss.stats.underAttack;
        }
    }
}