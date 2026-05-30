namespace AI26.BehaviorTree
{
    public class ActionLookAtPlayer : ActionTask
    {
        public ActionLookAtPlayer(BossScriptHub _boss) : base(_boss) { }

        public override bool Run()
        {
            if (boss.senses.playerTransform == null)
            {
                return false;
            }

            boss.movement.TurnTowardsTarget(boss.senses.playerTransform);
            return true;
        }
    }
}