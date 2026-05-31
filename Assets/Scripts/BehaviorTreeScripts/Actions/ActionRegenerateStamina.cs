using UnityEngine;

namespace AI26.BehaviorTree
{
    public class ActionRegenerateStamina : ActionTask
    {
        public ActionRegenerateStamina(BossScriptHub _boss) : base(_boss) { }

        public override bool Run()
        {
            boss.stats.isAttacking = false;
            boss.stats.readyToAttack = false;

            boss.stats.actualStamina += boss.stats.staminaRecoveryPerSecond * Time.deltaTime;
            boss.stats.actualStamina = Mathf.Min(boss.stats.actualStamina, boss.stats.maxStamina);
            return true;
        }
    }
}