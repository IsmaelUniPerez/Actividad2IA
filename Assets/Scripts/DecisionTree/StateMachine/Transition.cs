using System.Collections.Generic;

namespace Actividad2.StateMachine
{
    [System.Serializable]
    public class Transition
    {
        public List<StateAction> acciones = new List<StateAction>(); //Como bien se ha explicado en clase esta parte es opcional,
                                                                     //solo la necesitaríamos si quisieramos ejecutar una o varias acciones
                                                                     //al realizar la transición asignada
        public State estado_objetivo;//El estado al que se llegará si se cumple la condición
        public Condition condicion;//La condición que se debe cumplir para realizar la transición

        public bool IsTriggered()//Esta función se encargará de evaluar la condición de la transición, y devolverá true si se cumple, o false si no se cumple,
                                 //es similar a la función CheckCondition de la clase Decision
                                 //pero en este caso no es abstracta porque ya sabemos que la condición es un objeto de tipo Condition
                                 //y solo tenemos que llamar a su función Test() para evaluar si se cumple o no
        {
            //Si la condición no es null, evaluamos la condición y devolvemos false si no se cumple,
            //o true si se cumple, si la condición es null
            //devolvemos false porque no se puede realizar la transición sin una condición que evaluar
            if (condicion != null)
            {
                return condicion.Test();
            }
            return false;
        }
    }
}
