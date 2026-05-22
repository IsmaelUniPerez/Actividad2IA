using Actividad2.StateMachine;
using UnityEngine;

[CreateAssetMenu(fileName = "AccionEscribir", menuName = "StateMachine/Acciones/Escribir")]
public class EscribirTextoEnConsola : StateAction
{
    public override void Ejecutar()
    {
        Debug.Log("Escribiendo texto en la consola");
    }
}
