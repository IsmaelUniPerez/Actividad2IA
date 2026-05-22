using System.Collections.Generic;
using UnityEngine;

namespace Actividad2.StateMachine
{
    [CreateAssetMenu(fileName = "NuevoEstado", menuName = "StateMachine/State")]
    public class State : ScriptableObject
    {
        public List<StateAction> acciones_estado = new List<StateAction>();//Se ejecutan cada fotograma que el estado esté activo
        public List<StateAction> acciones_salida = new List<StateAction>();//Se ejecutan una sola vez al salir del estado
        public List<StateAction> acciones_entrada = new List<StateAction>();//Se ejecutan una sola vez al entrar en el estado
        public State estado_padre;//Este estado es el padre de este estado, es decir, el estado del que se ha llegado a este estado, lo necesitamos para poder volver atrás en la máquina de estados
        public List<Transition> transiciones = new List<Transition>();//Las transiciones que salen de este estado, cada una con su condición y su estado objetivo, son las flechas que unen los estados en la máquina de estados,
        public List<State> GetHierarchy()
        {
            List<State> jerarquia = new List<State>();
            State estado_actual = this;

            while (estado_actual != null)
            {
                jerarquia.Add(estado_actual);
                estado_actual = estado_actual.estado_padre;
            }

            jerarquia.Reverse(); // Del estado raíz al estado hoja
            return jerarquia;
        }
        public int GetLevel()
        {
            int contador = 0;
            State estado_actual = this;

            while (estado_actual.estado_padre != null)
            {
                contador += 1;
                estado_actual = estado_actual.estado_padre;
            }
            return contador;
        }
    }
}
