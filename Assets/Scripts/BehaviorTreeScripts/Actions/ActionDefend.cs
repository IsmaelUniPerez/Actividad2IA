namespace AI26.BehaviorTree
{
    public class ActionDefend : ActionTask
    {
        private string defenseMode;

        public ActionDefend(BossScriptHub _boss, string _defenseMode) : base(_boss)
        {
            defenseMode = _defenseMode;
        }

        public override bool Run()
        {
            boss.combat.ExecuteDefense(defenseMode);
            return true;
        }
    }
}