namespace AI26.BehaviorTree
{
    public class Sequence : CompositeTask
    {
        public Sequence(params Task[] tasks) : base(tasks) { }

        public override bool Run()
        {
            foreach (Task child in children)
            {
                if (!child.Run())
                {
                    return false;
                }

            }
            return true;
        }
    }
}