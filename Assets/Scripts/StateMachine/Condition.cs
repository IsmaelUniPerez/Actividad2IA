using UnityEngine;

namespace Actividad2.StateMachine
{
    public abstract class Condition : ScriptableObject
    {
        public abstract bool Checker();
    }
}

