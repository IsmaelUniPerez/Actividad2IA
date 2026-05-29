using UnityEngine;
using Actividad2.StateMachine;

[CreateAssetMenu(fileName = "ReadyToAttackTogglerAction", menuName = "StateMachine/Acciones/ReadyToAttackTogglerAction")]
public class ReadyToAttackTogglerAction : StateAction
{
    [Tooltip("El nombre del objetivo que tiene el script CharacterStats")]
    public string targetName;

    [Tooltip("MARCADO = true (Está listo) | DESMARCADO = false (Aún no está listo)")]
    public bool IsTrue = true;

public override void Execute()
{
    GameObject target = GameObject.Find(targetName);
    if (target != null)
    {
        CharacterStats stats = target.GetComponent<CharacterStats>();
        if (stats != null)
        {
            // Sobrescribimos la variable con el valor que hayas elegido en el Inspector
            stats.readyToAttack = IsTrue;
        }
    }
}
}