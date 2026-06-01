using UnityEngine;
using Actividad2.StateMachine;

[CreateAssetMenu(fileName = "UnderAttackTogglerAction", menuName = "StateMachine/Acciones/UnderAttackTogglerAction")]
public class UnderAttackTogglerAction : StateAction
{
    [Tooltip("El nombre del objetivo que tiene el script CharacterStats")]
    public string targetName;

    [Tooltip("MARCADO = true (Bajo ataque) | DESMARCADO = false (Seguro)")]
    public bool IsTrue = true;

    public override void Execute()
    {
        GameObject target = GameObject.Find(targetName);
        if (target != null)
        {
            CharacterStats stats = target.GetComponent<CharacterStats>();
            if (stats != null)
            {
                stats.underAttack = IsTrue;
            }
        }
    }
}
