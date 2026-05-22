using UnityEngine;

namespace Actividad2.StateMachine
{
    public abstract class StateAction : ScriptableObject
    {
        public abstract void Ejecutar(); //es similar a el script del arbol de comportamiento "Action"
    }
}