using UnityEngine;
using Actividad2.StateMachine;

[CreateAssetMenu(fileName = "Checker_ReadyToAttack", menuName = "StateMachine/Condiciones/ReadyToAttack")]
public class ReadyToAttackCondition : BoolCondition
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
                return stats.readyToAttack;
            }
        }
        return false;
    }
}