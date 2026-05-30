namespace AI26.BehaviorTree
{
    public class Selector : CompositeTask
    {
        public Selector(params Task[] tasks) : base(tasks) { }

        public override bool Run()
        {
            foreach (Task child in children)
            {
                if (child.Run())
                {
                    return true;
                }
            }
            return false;
        }
    }
}