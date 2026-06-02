namespace AI26.BehaviorTree
{
    public class ConditionThreatDetected : ConditionTask
    {
        public enum ThreatType { Projectile, Melee }
        private ThreatType type;

        public ConditionThreatDetected(BossScriptHub _boss, ThreatType _type) : base(_boss)
        {
            type = _type;
        }

        public override bool Run()
        {
            if (type == ThreatType.Projectile)
            {
                return boss.stats.incomingProjectileDetected;
            }
            else
            {
                return boss.stats.incomingMeleeDetected;
            }
        }
    }
}