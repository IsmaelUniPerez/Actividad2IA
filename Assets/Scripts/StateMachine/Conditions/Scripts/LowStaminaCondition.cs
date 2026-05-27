using Actividad2.StateMachine;
using UnityEngine;

[CreateAssetMenu(fileName = "LowStaminaCondition", menuName = "StateMachine/Condiciones/LowStamina")]
public class LowStaminaCondition : FloatCondition
{
    //No puedes asignar un GameObject a una variable de un ScriptableObject, así que lo identificamos por su nombre, aunque no es lo ideal
    [Tooltip("Nombre exacto del objetivo (GameObject)")]
    public string objetive = "Boss"; //Como no podemos arrastrar el GameObject, lo identificamos por su nombre

    public override float CheckerValue()
    {
        GameObject objetivo = GameObject.Find(objetive);
        if (objetivo != null)
        {
            CharacterStats stats = objetivo.GetComponent<CharacterStats>();
            if (stats != null)
            {
                return stats.actualStamina;//Retorna la stamina actual del objetivo y se la da a la condición para que la compare con el valor asignado en el inspector
            }
        }
        Debug.LogWarning("No se encontró al objetivo o no tiene CharacterStats");
        return 9999f;
    }
}