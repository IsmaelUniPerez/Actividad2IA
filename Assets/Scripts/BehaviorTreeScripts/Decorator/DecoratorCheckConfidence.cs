namespace AI26.BehaviorTree
{
    public class DecoratorCheckConfidence : DecoratorTask
    {
        public DecoratorCheckConfidence(BossScriptHub _boss, Task _child) : base(_boss, _child) { }

        public override bool Run()
        {
            if (boss.stats.actualConfidence > 50f && !boss.stats.IsFeelingDefensive)
            {
                return false;
            }

            return child.Run();
        }
    }
}