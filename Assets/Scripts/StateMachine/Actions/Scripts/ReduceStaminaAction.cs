using UnityEngine;
using Actividad2.StateMachine;

[CreateAssetMenu(fileName = "ReduceStamina", menuName = "StateMachine/Acciones/ReduceStamina")]
public class ReduceStaminaAction : StateAction
{
    [Tooltip("El nombre del objetivo al que le vamos a restar resistencia (ej. 'Boss' o 'Player')")]
    public string targetName = "Boss";

    [Tooltip("La cantidad de resistencia que perderá al ejecutarse esta acción")]
    public float cuantity = 10f;

    public override void Execute()
    {
        GameObject target = GameObject.Find(targetName);

        if (target != null)
        {
            CharacterStats stats = target.GetComponent<CharacterStats>();

            if (stats != null)
            {
                stats.actualStamina -= cuantity;
                stats.actualStamina = Mathf.Max(stats.actualStamina, 0f);
            }
            else
            {
                Debug.LogWarning("ReduceStaminaAction: El objetivo no tiene CharacterStats.");
            }
        }
        else
        {
            Debug.LogWarning("ReduceStaminaAction: No se encontró a " + targetName);
        }
    }
}