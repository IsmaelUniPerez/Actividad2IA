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
        [SerializeField] public List<Transition> transitions = new List<Transition>();//Las transiciones que salen de este estado, cada una con su condición y su estado objetivo, son las flechas que unen los estados en la máquina de estados,
    }
}
