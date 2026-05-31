namespace AI26.BehaviorTree
{
    public class ConditionCheckStamina : ConditionTask
    {
        public ConditionCheckStamina(BossScriptHub _boss) : base(_boss) { }

        public override bool Run()
        {
            if (boss.stats.actualStamina <= boss.stats.minStamina)
            {
                boss.stats.isExhaustedSleeping = true;
            }

            if (boss.stats.isExhaustedSleeping)
            {
                if (boss.stats.actualStamina >= 80f)
                {
                    boss.stats.isExhaustedSleeping = false;
                    boss.stats.readyToAttack = true;
                    return false;
                }
                return true;
            }
            return false;
        }
    }
}