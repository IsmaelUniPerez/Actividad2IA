using UnityEngine;
using Actividad2.StateMachine;

[CreateAssetMenu(fileName = "RecoverStamina", menuName = "StateMachine/Acciones/RecoverStamina")]
public class RecoverStaminaAction : StateAction
{
    [Tooltip("El nombre del objetivo que va a recuperar resistencia (ej. 'Boss')")]
    public string targetName = "Boss";

    [Tooltip("La cantidad de resistencia que recuperará al ejecutarse esta acción")]
    public float quantity = 10f;

    [Tooltip("El tope máximo de estamina para que no recupere hasta el infinito")]
    public float MaxStamina = 100f;

    public override void Execute()
    {
        GameObject target = GameObject.Find(targetName);

        if (target != null)
        {
            CharacterStats stats = target.GetComponent<CharacterStats>();

            if (stats != null)
            {
                stats.actualStamina += quantity;
                stats.actualStamina = Mathf.Min(stats.actualStamina, MaxStamina);
            }
            else
            {
                Debug.LogWarning("RecoverStaminaAction: El objetivo no tiene CharacterStats.");
            }
        }
        else
        {
            Debug.LogWarning("RecoverStaminaAction: No se encontró a " + targetName);
        }
    }
}