namespace Actividad2.DecisionTree
{
    public abstract class Decision : DecisionTreeNode
    {
        //nodo_true: DecisionTreeNode
        //nodo_false: DecisionTreeNode
        //valor: object
        public DecisionTreeNode nodo_true;
        public DecisionTreeNode nodo_false;
        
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
