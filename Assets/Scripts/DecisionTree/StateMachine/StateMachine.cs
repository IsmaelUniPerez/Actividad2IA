using System.Collections.Generic;
using UnityEngine;

namespace Actividad2.StateMachine
{
    public class StateMachine : MonoBehaviour
    {
        public State estado_inicial; //El estado por defecto, lo necesitamos para arrancar
        [SerializeField] private State estado_actual;//Aquí lo importante, el estado actual, que es el que se va a evaluar cada frame para ejecutar sus acciones
        public void Awake()
        {
            estado_actual = estado_inicial;//Al arrancar la máquina de estados, el estado actual es el estado inicial
        }
        //BUILD IN PROGRESS
        //public void Update()
        //{
        //    if (estado_actual == null) return;
        //    List<State> jerarquia = estado_actual.GetHierarchy();
        //    Transition mejor_transicion = null;
        //    int mejor_nivel = int.MaxValue;
        //    foreach (State estado in jerarquia)
        //    {
        //        int nivel_del_estado = estado.GetLevel();

        //        foreach (Transition transicion in estado.transiciones)
        //        {
        //            if (transicion.IsTriggered())
        //            {
        //                if (nivel_del_estado < mejor_nivel)
        //                {
        //                    mejor_nivel = nivel_del_estado;
        //                    mejor_transicion = transicion;
        //                }
        //            }
        //        }
        //    }

        //}
    }
}