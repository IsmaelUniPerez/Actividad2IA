using Actividad2.StateMachine;
using UnityEngine;

[CreateAssetMenu(fileName = "Condition_CheckColliderTag", menuName = "StateMachine/Condiciones/Check Collider Tag")]
public class TagColliderCondition : Condition
{
    [Tooltip("El nombre del GameObject que hace de zona (el que tiene el BoxCollider)")]
    public string zoneName;

    [Tooltip("El Tag de los personajes u objetos que queremos detectar (ej. 'Player' o 'Enemy')")]
    public string targetTag;

    public override bool Checker()
    {
        GameObject zone = GameObject.Find(zoneName);

        if (zone != null)
        {
            Collider zoneCollider = zone.GetComponent<Collider>();

            if (zoneCollider != null)
            {
                GameObject[] targets = GameObject.FindGameObjectsWithTag(targetTag);
                foreach (GameObject target in targets)
                {
                    Collider targetCollider = target.GetComponent<Collider>();

                    if (targetCollider != null)
                    {
                        if (zoneCollider.bounds.Intersects(targetCollider.bounds))
                        {
                            return true;
                        }
                    }
                }
            }
        }
        return false;
    }
}
