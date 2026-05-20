namespace Actividad2.StateMachine
{
    public abstract class FloatCondition : Condition
    {
        public float valor_minimo;
        public float valor_maximo;
        public abstract float TestValue();
        public override bool Test()
        {
            return valor_maximo >= TestValue() && valor_minimo <= TestValue();
        }
    }
}
