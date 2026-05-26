using UnityEngine;
using Actividad2.StateMachine;

[CreateAssetMenu(fileName = "Condition_NOT", menuName = "StateMachine/Condiciones/NOT Logic")]
public class NotCondition : Condition
{
    [Tooltip("Esta condición devolverá lo CONTRARIO a lo que devuelva la condición que pongas aquí")]
    public Condition condicion;

    public override bool Checker()
    {
        // Control de seguridad por si se nos olvida arrastrar el archivo en el Inspector
        if (condicion == null)
        {
            Debug.LogWarning("La condición NOT está vacía.");
            return false;
        }

        // El operador '!' invierte el valor booleano
        return !condicion.Checker();
    }
}