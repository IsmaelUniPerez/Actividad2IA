using System.Collections.Generic;
using UnityEngine.AdaptivePerformance;

namespace Actividad2.StateMachine
{
    public class Transition
    {
        public List<StateAction> acciones = new List<StateAction>();
        public State estado_objetivo;
        public Condition condicion;

        public bool IsTriggered()
        {
            if (condicion != null)
            {
                return condicion.Test();
            }
            return false;
        }
    }
}
