using UnityEngine;

namespace AI26.BehaviorTree
{
    public class ActionDeepSleep : ActionTask
    {
        public ActionDeepSleep(BossScriptHub _boss) : base(_boss) { }

        public override bool Run()
        {
            boss.combat.StopDefense();

            boss.stats.isAttacking = false;
            boss.stats.readyToAttack = true;

            if (boss.stats.actualStamina < boss.stats.maxStamina)
            {
                boss.stats.actualStamina += boss.stats.staminaRecoveryPerSecond * Time.deltaTime;
                boss.stats.actualStamina = Mathf.Min(boss.stats.actualStamina, boss.stats.maxStamina);
            }

            if (boss.stats.actualConfidence < boss.stats.maxConfidence)
            {
                boss.stats.actualConfidence += boss.stats.confidenceRecoveryPerSecond * Time.deltaTime;
                boss.stats.actualConfidence = Mathf.Min(boss.stats.actualConfidence, boss.stats.maxConfidence);
            }

            return true;
        }
    }
}