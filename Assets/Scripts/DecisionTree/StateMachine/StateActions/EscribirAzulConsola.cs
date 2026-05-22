using Actividad2.StateMachine;
using UnityEngine;

[CreateAssetMenu(fileName = "AccionEscribirAzul", menuName = "StateMachine/Acciones/Escribir Azul")]
public class EscribirAzulConsola : StateAction
{
    public override void Ejecutar()
    {
        Debug.Log("Soy el estado azul");
    }
}

