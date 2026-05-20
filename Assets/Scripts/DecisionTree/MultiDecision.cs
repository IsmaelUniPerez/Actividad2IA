using System.Collections.Generic;
namespace Actividad2.DecisionTree
{
    public abstract class MultiDecision : Decision
    {
        //nodos_hijo: DecisionTreeNode[]
        //valor: object
        //en su momento pensé en usar un array, pero como pone en los apuntes  necesitamos una estructura de datos compleja
        //parecido a un hashmap, donde el tipo de dato del valor no importa 
        public Dictionary<object, DecisionTreeNode> nodos_hijos = new Dictionary<object, DecisionTreeNode>();

        //como hereda de Decision, valor ya está definido como object, así que no hace falta volver a definirlo aquí,
        //cada clase concreta que herede de MultiDecision puede asignarle el valor que quiera y usarlo a su manera,
        //sin importar el tipo de dato que sea
        protected abstract object GetValue(); //esta función abstracta se encargará de obtener el valor que se usará para decidir qué nodo hijo evaluar,
                                              //cada clase concreta que herede de MultiDecision implementará esta función a su manera,
                                              //dependiendo del tipo de dato que sea valor y de cómo quiera obtenerlo
        //override DecisionTreeNode Evaluate()
        //{
        //      nodos_hijo[valor].Evaluate()
        //}
        public override DecisionTreeNode Evaluate()
        {
            //primero obtenemos el valor que se usará para decidir qué nodo hijo evaluar, llamando a la función abstracta GetValue()
            object valorActual = GetValue();
            if (nodos_hijos.ContainsKey(valorActual))
            {
                return nodos_hijos[valorActual].Evaluate();
            }
            else 
            {  
                return null;
            }
        }
    }
}