using System.Collections.Generic;
using UnityEngine;
using Actividad2.StateMachine;

[CreateAssetMenu(fileName = "Condiction_AND", menuName = "StateMachine/Condiciones/AND Logic")]
public class ANDCondition : Condition
{
    [Tooltip("Todas las condiciones de esta lista deben ser TRUE para que la transición ocurra")]
    public List<Condition> conditons = new List<Condition>();

    public override bool Checker()
    {
        if (conditons == null || conditons.Count == 0)
        {
            return false;
        }

        foreach (Condition cond in conditons)
        {
            if (cond != null && !cond.Checker())
            {
                return false;
            }
        }

        return true;
    }
}