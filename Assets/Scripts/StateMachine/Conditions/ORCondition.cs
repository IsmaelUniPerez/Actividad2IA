using System.Collections.Generic;
using UnityEngine;
using Actividad2.StateMachine;

[CreateAssetMenu(fileName = "Condition_OR", menuName = "StateMachine/Condiciones/OR Logic")]
public class OrCondition : Condition
{
    [Tooltip("Con que SOLO UNA condición de esta lista sea TRUE, la transición ocurrirá")]
    public List<Condition> conditions = new List<Condition>();

    public override bool Checker()
    {
        if (conditions == null || conditions.Count == 0)
        {
            return false;
        }

        foreach (Condition cond in conditions)
        {
            if (cond != null && cond.Checker())
            {
                return true;
            }
        }
        return false;
    }
}
