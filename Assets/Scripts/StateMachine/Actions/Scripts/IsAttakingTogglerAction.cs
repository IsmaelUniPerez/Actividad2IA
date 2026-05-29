using UnityEngine;
using Actividad2.StateMachine;

[CreateAssetMenu(fileName = "IsAttakingTogglerAction", menuName = "StateMachine/Acciones/IsAttakingTogglerAction")]
public class IsAttakingTogglerAction : StateAction
{
    [Tooltip("El nombre del objetivo que tiene el script CharacterStats")]
    public string targetName;

    [Tooltip("MARCADO = true (Empieza a atacar) | DESMARCADO = false (Deja de atacar)")]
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
                stats.isAttacking = IsTrue;
            }
        }
    }
}