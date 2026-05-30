namespace AI26.BehaviorTree
{
    public class ConditionCheckAngle : ConditionTask
    {
        private bool checkIsInFront;

        public ConditionCheckAngle(BossScriptHub _boss, bool _checkIsInFront) : base(_boss)
        {
            checkIsInFront = _checkIsInFront;
        }

        public override bool Run()
        {
            if (boss.senses.playerTransform == null) return false;

            float currentAngle = boss.senses.AngleToPlayer;
            float frontalThreshold = boss.stats.frontalAngleThreshold;

            if (checkIsInFront)
            {
                return currentAngle <= frontalThreshold;
            }
            else
            {
                return currentAngle > frontalThreshold;
            }
        }
    }
}