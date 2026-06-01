using Actividad2.StateMachine;
using UnityEngine;

[CreateAssetMenu(fileName = "Condition_CheckCollider", menuName = "StateMachine/Condiciones/Check Collider")]
public class ColliderCondition : Condition
{
    [Tooltip("El nombre del GameObject que hace de zona (el que tiene el BoxCollider en modo Trigger)")]
    public string zoneName;

    [Tooltip("El nombre del personaje que queremos saber si ha entrado (ej. 'Player')")]
    public string targetName;

    public override bool Checker()
    {
        GameObject zone = GameObject.Find(zoneName);
        GameObject target = GameObject.Find(targetName);

        if (zone != null && target != null)
        {
            Collider zoneCollider = zone.GetComponent<Collider>();
            Collider targetCollider = target.GetComponent<Collider>();

            if (zoneCollider != null && targetCollider != null)
            {
                return zoneCollider.bounds.Intersects(targetCollider.bounds);
            }
        }

        return false;
    }
}