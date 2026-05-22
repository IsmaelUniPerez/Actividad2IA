using Actividad2.StateMachine;
using UnityEngine;

[CreateAssetMenu(fileName = "AccionEscribirRojo", menuName = "StateMachine/Acciones/Escribir Rojo")]
public class EscribirRojoConsola : StateAction
{
    public override void Ejecutar()
    {
        Debug.Log("Soy el estado rojo");
    }
}
