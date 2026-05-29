using UnityEngine;
using Actividad2.StateMachine;

[CreateAssetMenu(fileName = "RotateObjectAction", menuName = "StateMachine/Acciones/RotateObject")]
public class RotateObjectAction : StateAction
{
    [Tooltip("El nombre del objeto que va a rotar (ej. 'Boss')")]
    public string targetName;

    [Tooltip("La rotación final en grados (X, Y, Z)")]
    public Vector3 targetRotation = new Vector3(90f, 0f, 0f);

    public override void Execute()
    {
        GameObject objetivo = GameObject.Find(targetName);

        if (objetivo != null)
        {
            objetivo.transform.rotation = Quaternion.Euler(targetRotation);
        }
        else
        {
            Debug.LogWarning("RotarObjetoAction no pudo encontrar a: " + targetName);
        }
    }
}