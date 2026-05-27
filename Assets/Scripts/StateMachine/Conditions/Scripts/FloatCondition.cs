using UnityEngine;

namespace Actividad2.StateMachine
{
    public abstract class FloatCondition : Condition
    {
        public float max_value;
        public float min_value;
        public abstract float CheckerValue();
        public override bool Checker()
        {
            return max_value >= CheckerValue() && min_value <= CheckerValue();
        }
    }
}
