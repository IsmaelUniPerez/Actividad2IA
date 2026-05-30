using System.Collections.Generic;

namespace AI26.BehaviorTree
{
    public abstract class CompositeTask : Task
    {
        protected List<Task> children = new();
        public CompositeTask(params Task[] tasks)
        {
            children.AddRange(tasks);
        }
    }
}