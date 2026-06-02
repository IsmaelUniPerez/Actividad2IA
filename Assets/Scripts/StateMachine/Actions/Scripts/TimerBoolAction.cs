using UnityEngine;
using Actividad2.StateMachine;

[CreateAssetMenu(fileName = "Action_TimerBool", menuName = "StateMachine/Acciones/Timer Bool Action")]
public class TimerBoolAction : StateAction
{
    [Tooltip("El nombre del objetivo que tiene el script CharacterStats")]
    public string targetName;

    [Tooltip("Nombre ÚNICO para este reloj (ej. 'AttackDuration' o 'AttackCooldown')")]
    public string timerID;

    [Tooltip("Segundos que van a pasar hasta que se cambie el booleano")]
    public float duration = 0f;
    public enum StatBool { IsAttacking, ReadyToAttack, UnderAttack }
    [Tooltip("¿Qué variable queremos cambiar cuando el tiempo acabe?")]
    public StatBool boolToChange;

    [Tooltip("¿A qué valor queremos que cambie (Marcado = True, Desmarcado = False)?")]
    public bool targetValue = false;

    public override void Execute()
    {
        GameObject boss = GameObject.Find(targetName);
        if (boss == null) return;

        CharacterStats stats = boss.GetComponent<CharacterStats>();
        if (stats == null) return;
        if (!stats.timers.ContainsKey(timerID))
        {
            stats.timers.Add(timerID, duration);
        }

        if (stats.timers[timerID] <= 0f) return;

        stats.timers[timerID] -= Time.deltaTime;

        if (stats.timers[timerID] <= 0f)
        {
            if (boolToChange == StatBool.IsAttacking)
            {
                stats.isAttacking = targetValue;
            }
            else if (boolToChange == StatBool.ReadyToAttack)
            {
                stats.readyToAttack = targetValue;
            }
            else if (boolToChange == StatBool.UnderAttack)
            {
                stats.underAttack = targetValue;
            }

            Debug.Log($"[{timerID}] Finished. {boolToChange} is now {targetValue}");
        }
    }
}