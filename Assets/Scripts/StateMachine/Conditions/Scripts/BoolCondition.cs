using UnityEngine;

namespace Actividad2.StateMachine
{
    public abstract class BoolCondition : Condition
    {
        [Tooltip("¿Quieres que la condición se cumpla cuando sea Verdadero o Falso?")]
        public bool IsTrueValue = true;
        public abstract bool CheckerValue();
        public override bool Checker()
        {
            return CheckerValue() == IsTrueValue;
        }
    }
}