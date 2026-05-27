using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

namespace Actividad2.StateMachine
{
    public class StateMachine : MonoBehaviour
    {
        public State initial_state; //El estado por defecto, lo necesitamos para arrancar
        [SerializeField]private State actual_state;//Aquí lo importante, el estado actual, que es el que se va a evaluar cada frame para ejecutar sus acciones
        private Transition triggered;
        public void Awake()
        {
            actual_state = initial_state;//Al arrancar la máquina de estados, el estado actual es el estado inicial
        }
        private void Start()//Esta la pongo para ejecutar las acciones de entrada del estado inicial, si las tiene
        {
            if (actual_state != null)
            {
                ExecuteActions(actual_state.entry_actions);
            }
        }
        public void Update()
        {
            if (actual_state == null) return;//Si no hay un estado actual, no hacemos nada, por seguridad mas que nada
            triggered = null;//Reseteamos la transición disparada, para que no se quede con la transición del frame anterior, si es que no se ha disparado ninguna nueva
            foreach (Transition transicion in actual_state.transitions)//Recorremos todas las transiciones del estado actual para saber si alguna se cumple
            {
                if (transicion.IsTriggered())
                {
                    triggered = transicion;
                    break;
                }
            }
            if (triggered != null)
            {
                //Si tras comprobar hay alguna que se ha disparado ejecutamos las acciones de salida
                //y las acciones de entrada pasando por las de transición, y cambiamos el estado actual al estado destino de la transición
                ExecuteActions(actual_state.exit_actions);
                ExecuteActions(triggered.actions);
                actual_state = triggered.targetState;
                ExecuteActions(actual_state.entry_actions);
            }
            else
            {//Si no, solo ejecutamos las acciones del estado actual
                ExecuteActions(actual_state.state_actions);
            }
        }
        private void ExecuteActions(List<StateAction> actions)
        {
            //esta función es para ejecutar una lista de acciones, ya sea las de entrada, salida, transición o estado, para no repetir código
            if (actions == null) return;

            foreach (StateAction action in actions )
            {
                if (action != null)
                {
                    action.Execute();
                }
            }
        }
    }
}