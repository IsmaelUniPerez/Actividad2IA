using Actividad2.StateMachine;
using UnityEngine;

[CreateAssetMenu(fileName = "DistanceChecker", menuName = "StateMachine/Condiciones/DistanceChecker")]
public class DistanceCondition : FloatCondition
{
    [Tooltip("Nombre del primer objeto")]
    public string firstObjective = "Boss";

    [Tooltip("Nombre del segundo objeto")]
    public string secondObjective = "Player";

    public override float CheckerValue()
    {
        GameObject origen = GameObject.Find(firstObjective);
        GameObject destino = GameObject.Find(secondObjective);
        if (origen != null && destino != null)
        {
            return Vector3.Distance(origen.transform.position, destino.transform.position);
        }
        Debug.LogWarning("DistanceCondition no pudo encontrar a " + firstObjective + " o a " + secondObjective);
        return 9999f;
    }
}
