using Actividad2.StateMachine;
using UnityEngine;

[CreateAssetMenu(fileName = "CheckCollider", menuName = "StateMachine/Condiciones/Check Collider")]
public class ColliderCondition : Condition
{
    [Tooltip("El nombre del GameObject que hace de zona (el que tiene el BoxCollider)")]
    public string zoneName;

    [Tooltip("El nombre del personaje que queremos saber si ha entrado (ej. 'Jugador')")]
    public string objetiveName;

    public override bool Checker()
    {
        GameObject zona = GameObject.Find(zoneName);
        GameObject objetivo = GameObject.Find(objetiveName);

        if (zona != null && objetivo != null)
        {
            Collider colliderZona = zona.GetComponent<Collider>();
            Collider colliderObjetivo = objetivo.GetComponent<Collider>();
            if (colliderZona != null && colliderObjetivo != null)
            {
                return colliderZona.bounds.Intersects(colliderObjetivo.bounds);
            }
        }
        return false;
    }
}