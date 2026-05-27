using UnityEngine;

namespace Actividad2.StateMachine
{
    public abstract class IntCondition : Condition
    {
        [Tooltip("El valor exacto que debe tener la variable para que la condición sea TRUE")]
        public int value;
        public abstract int GetActualValue();
        public override bool Checker()
        {
            return GetActualValue() == value;
        }
    }
}
