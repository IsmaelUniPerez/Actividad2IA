namespace Actividad2.DecisionTree
{
    public abstract class Action : DecisionTreeNode
    {
        public override DecisionTreeNode Evaluate()
        {
            //Aqui se ejecuta la accion, por ejemplo, mover a un enemigo, atacar, etc y luego se retorna el nodo siguiente, que en este caso es null porque es una accion y no una decision
            return this;
        }
    }
}

