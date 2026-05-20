using System.Collections.Generic;
using UnityEngine.AdaptivePerformance;

namespace Actividad2.StateMachine
{
    public class State
    {
        public List<StateAction> acciones_estado = new List<StateAction>();
        public List<StateAction> acciones_salida = new List<StateAction>();
        public List<StateAction> acciones_entrada = new List<StateAction>();
        public State estado_padre;
        public List<Transition> transiciones = new List<Transition>();
    }
}
