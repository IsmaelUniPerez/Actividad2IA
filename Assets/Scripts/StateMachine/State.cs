using System.Collections.Generic;
using UnityEngine;

namespace Actividad2.StateMachine
{
    [CreateAssetMenu(fileName = "NuevoEstado", menuName = "StateMachine/State")]
    public class State : ScriptableObject
    {
        [SerializeField] public List<StateAction> state_actions = new List<StateAction>();//Se ejecutan cada fotograma que el estado esté activo
        [SerializeField] public List<StateAction> exit_actions = new List<StateAction>();//Se ejecutan una sola vez al salir del estado
        [SerializeField] public List<StateAction> entry_actions = new List<StateAction>();//Se ejecutan una sola vez al entrar en el estado
        [SerializeField] public State parent_state;//Éste estado es parte de otro estado, primero se ejecutan las acciones del estado padre, luego las de este estado,
        //de ésta forma se pueden crear jerarquías de estados, por ejemplo lo usaremos para el estado de combate cuerpo a cuerpo, que contendrá varios tipos de ataque
        [SerializeField] public List<Transition> transitions = new List<Transition>();//Las transiciones que salen de este estado, cada una con su condición y su estado objetivo, son las flechas que unen los estados en la máquina de estados,
        public List<State> GetHierarchy()
        {
            List<State> jerarquia = new List<State>();
            State estado_actual = this;

            while (estado_actual != null)
            {
                jerarquia.Add(estado_actual);
                estado_actual = estado_actual.parent_state;
            }

            jerarquia.Reverse(); //Del estado raíz al estado hoja
            return jerarquia;
        }
        public int GetLevel()
        {
            int contador = 0;
            State estado_actual = this;

            while (estado_actual.parent_state != null)
            {
                contador += 1;
                estado_actual = estado_actual.parent_state;
            }
            return contador;
        }
    }
}
