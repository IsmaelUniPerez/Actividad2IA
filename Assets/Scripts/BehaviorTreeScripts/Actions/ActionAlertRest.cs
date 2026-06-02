using UnityEngine;

namespace AI26.BehaviorTree
{
    public class ActionAlertRest : ActionTask
    {
        private float cachedModifier = 1f;
        private bool wasUnderAttackLastFrame = false;

        public ActionAlertRest(BossScriptHub _boss) : base(_boss) { }

        public override bool Run()
        {
            if (boss.stats.underAttack && !wasUnderAttackLastFrame)
            {
                cachedModifier = Mathf.Clamp01(boss.stats.actualConfidence / boss.stats.maxConfidence);
            }
            wasUnderAttackLastFrame = boss.stats.underAttack;
            boss.combat.StopDefense();
            float staminaIncrement = 15f * cachedModifier * Time.deltaTime;
            float confidenceIncrement = 5f * cachedModifier * Time.deltaTime;
            boss.combat.ApplyTickRecovery(staminaIncrement / Time.deltaTime, confidenceIncrement / Time.deltaTime);
            return true;
        }
    }
}