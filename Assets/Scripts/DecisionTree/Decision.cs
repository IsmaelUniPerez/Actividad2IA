namespace Actividad2.DecisionTree
{
    public abstract class Decision : DecisionTreeNode
    {
        //nodo_true: DecisionTreeNode
        //nodo_false: DecisionTreeNode
        //valor: object
        public DecisionTreeNode nodo_true;//Si la condición se cumple pasamos a este nodo
        public DecisionTreeNode nodo_false;//Si la condición no se cumple pasamos a este nodo

        //como estamos ahciendo una clase abtracta y lo que nos importa es hacer el molde
        //y no el valor o su tipo, lo dejamos como object, para que cada clase concreta que herede de Decision
        //asigne el valor que quiera y lo use a su manera, sin importar el tipo de dato que sea
        public object valor;

        //para saber si este dato cumple la condición o no, cada clase concreta que herede de Decision implementará esta función a su manera,
        //dependiendo del tipo de dato que sea valor y de la condición que quiera evaluar
        protected abstract bool CheckCondition();
       
        //override DecisionTreeNode Evaluate()
        //{
        //  si la condición se cumple para valor,
        //  nodo_true.Evaluate()
        //  si no,
        //  nodo_false.Evaluate()
        //}
        public override DecisionTreeNode Evaluate()
        {
            //en los apuntes no indica como se hace esta funcion
            //como usamos un object no sabemos el tipo de dato que puede ser
            //por eso he decidido que cada clase implemente a su vez un CheckCondition de tal forma
            //que la clase Decision pueda evaluar si ir por el nodo true o por el false
            //si no podría llegar un valor que no sea booleano y no sabríamos como evaluarlo
            if (CheckCondition())
            {
                return nodo_true.Evaluate();
            }
            else
            {
                return nodo_false.Evaluate();
            }
        }
    }   
}
