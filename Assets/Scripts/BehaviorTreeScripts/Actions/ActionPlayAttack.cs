using UnityEngine;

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
            if (boss.stats.isExhaustedSleeping)
            {
                return false;
            }

            if (boss.stats.isAttacking || !boss.stats.readyToAttack)
            {
                return true;
            }

            boss.combat.ExecuteAttack(attackType);
            return true;
        }
    }
}