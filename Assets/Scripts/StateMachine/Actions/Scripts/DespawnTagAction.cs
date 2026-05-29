using UnityEngine;
using Actividad2.StateMachine;

[CreateAssetMenu(fileName = "Accion_DespawnPorTag", menuName = "StateMachine/Acciones/Despawnear Por Tag")]
public class DespawnTagAction : StateAction
{
    [Tooltip("La etiqueta (Tag) exacta de los objetos que quieres borrar de la escena")]
    public string tagADestruir = "ProyectilBoss";

    public override void Execute()
    {
        GameObject[] objetos = GameObject.FindGameObjectsWithTag(tagADestruir);
        if (objetos.Length > 0)
        {
            foreach (GameObject obj in objetos)
            {
                Destroy(obj);
            }
        }
        else
        {
            Debug.Log("No había objetos con el tag: " + tagADestruir + " para despawnear.");
        }
    }
}