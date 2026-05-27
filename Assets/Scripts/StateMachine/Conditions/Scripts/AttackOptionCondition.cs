using UnityEngine;
using Actividad2.StateMachine;

[CreateAssetMenu(fileName = "AttackOption", menuName = "StateMachine/Condiciones/Attack Option")]
public class AttackOptionCondition : IntCondition
{
    [Tooltip("Nombre del objeto que tiene las estadísticas (ej. 'Boss')")]
    public string objetiveName;

    public override int GetActualValue()
    {
        GameObject objetivo = GameObject.Find(objetiveName);

        if (objetivo != null)
        {
            CharacterStats stats = objetivo.GetComponent<CharacterStats>();
            if (stats != null)
            {
                return stats.atackOpcion;
            }
        }
        return -1;
    }
}