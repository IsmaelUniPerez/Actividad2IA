namespace AI26.BehaviorTree
{
    public class ActionPlayAttack : ActionTask
    {
        private string attackType;

        public ActionPlayAttack(BossScriptHub _boss, string _attackType) : base(_boss)
        {
            attackType = _attackType;
        }

        public override bool Run()
        {
            if (!boss.stats.readyToAttack || boss.stats.isAttacking)
            {
                return false;
            }

            if (attackType == "Sleeping/Inactive")
            {
                return true;
            }

            boss.combat.ExecuteAttack(attackType);
            return true;
        }
    }
}