using UnityEngine;
using Actividad2.StateMachine;

[CreateAssetMenu(fileName = "Checker_IsAttacking", menuName = "StateMachine/Condiciones/IsAttacking")]
public class IsAttackingCondition : BoolCondition
{

    public string objetiveName;


    public override bool CheckerValue()
    {
        GameObject objetivo = GameObject.Find(objetiveName);
        if (objetivo != null)
        {
            CharacterStats stats = objetivo.GetComponent<CharacterStats>();
            if (stats != null)
            {
                return stats.isAttacking;
            }
        }
        return false;
    }
}