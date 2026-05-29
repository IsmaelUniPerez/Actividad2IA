using UnityEngine;
using Actividad2.StateMachine;

[CreateAssetMenu(fileName = "Action_ClearTimer", menuName = "StateMachine/Acciones/Clear Timer")]
public class ClearTimerAction : StateAction
{
    [Tooltip("El nombre del objetivo que tiene el script CharacterStats")]
    public string targetName;

    [Tooltip("El nombre EXACTO del reloj que quieres borrar (ej. 'GenericTimer')")]
    public string timerID;

    public override void Execute()
    {
        GameObject boss = GameObject.Find(targetName);
        if (boss == null) return;

        CharacterStats stats = boss.GetComponent<CharacterStats>();
        if (stats != null)
        {
            // Verificamos si el reloj existe en el diccionario
            if (stats.timers.ContainsKey(timerID))
            {
                // Lo borramos por completo
                stats.timers.Remove(timerID);
                Debug.Log($"[{timerID}] Timer cleared successfully on exit.");
            }
        }
    }
}