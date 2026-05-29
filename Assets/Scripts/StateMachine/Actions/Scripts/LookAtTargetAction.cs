using UnityEngine;
using Actividad2.StateMachine;

[CreateAssetMenu(fileName = "LookAtPlayerAction", menuName = "StateMachine/Acciones/LookAtPlayerAction")]
public class LookAtTargetAction : StateAction
{
    public string targetToMoveName;
    public string targetToLookAt;

    public override void Execute()
    {
        GameObject boss = GameObject.Find(targetToMoveName);
        GameObject player = GameObject.Find(targetToLookAt);

        if (boss != null && player != null)
        {
            boss.transform.LookAt(player.transform.position);
        }
    }
}
