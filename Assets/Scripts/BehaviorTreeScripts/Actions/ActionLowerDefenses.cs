namespace AI26.BehaviorTree
{
    public class ActionLowerDefenses : ActionTask
    {
        public ActionLowerDefenses(BossScriptHub _boss) : base(_boss) { }
        public override bool Run()
        {
            boss.combat.StopDefense();
            return true;
        }
    }
}