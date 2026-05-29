using Actividad2.StateMachine;
using UnityEngine;

[CreateAssetMenu(fileName = "AccionEscribir", menuName = "StateMachine/Acciones/Escribir")]
public class EscribirTextoEnConsola : StateAction
{
    [SerializeField]
    private string texto;

    public override void Execute()
    {
        Debug.Log(texto);
    }
}
