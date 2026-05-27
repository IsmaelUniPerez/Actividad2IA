using UnityEngine;
using Actividad2.StateMachine;

[CreateAssetMenu(fileName = "Checker_UnderAttack", menuName = "StateMachine/Condiciones/UnderAttack")]
public class UnderAttackCondition : BoolCondition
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
                return stats.underAttack;
            }
        }
        return false;
    }
}