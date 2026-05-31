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
            if (!boss.stats.readyToAttack || boss.stats.isAttacking)
            {
                return false;
            }

            if (attackType == "Sleeping/Inactive")
            {
                boss.stats.isAttacking = false;
                boss.stats.readyToAttack = true;

                if (boss.stats.actualStamina < boss.stats.maxStamina)
                {
                    boss.stats.actualStamina += boss.stats.staminaRecoveryPerSecond * Time.deltaTime;
                    boss.stats.actualStamina = Mathf.Min(boss.stats.actualStamina, boss.stats.maxStamina);
                }
                return true;
            }

            boss.combat.ExecuteAttack(attackType);
            return true;
        }
    }
}