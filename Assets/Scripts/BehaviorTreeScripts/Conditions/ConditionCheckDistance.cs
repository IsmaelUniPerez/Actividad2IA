namespace AI26.BehaviorTree
{
    public class ConditionCheckDistance : ConditionTask
    {
        public enum DistanceMode { CloserThanMelee, FurtherThanMelee }
        private DistanceMode mode;

        public ConditionCheckDistance(BossScriptHub _boss, DistanceMode _mode) : base(_boss)
        {
            mode = _mode;
        }

        public override bool Run()
        {
            if (boss.senses.playerTransform == null) return false;

            float currentDist = boss.senses.DistanceToPlayer;
            float meleeLimit = boss.stats.meleeRange;

            if (mode == DistanceMode.CloserThanMelee)
            {
                return currentDist <= meleeLimit;
            }
            else
            {
                return currentDist > meleeLimit;
            }
        }
    }
}