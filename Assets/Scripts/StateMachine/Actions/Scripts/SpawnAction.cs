using UnityEngine;
using Actividad2.StateMachine;

[CreateAssetMenu(fileName = "Accion_Spawn", menuName = "StateMachine/Acciones/SpawnObject")]
public class SpawnAction : StateAction
{
    [Tooltip("El Prefab que quieres hacer aparecer (ej. un esbirro o una magia)")]
    public GameObject prefab;

    [Tooltip("El objeto del que saldrá (ej. 'Boss' o 'PuntoSpawn')")]
    public string spawnTargetName;

    public bool useOriginalRotation = true;

    public override void Execute()
    {
        Spawn();
    }
    protected GameObject Spawn()
    {
        GameObject origen = GameObject.Find(spawnTargetName);
        if (origen != null && prefab != null)
        {
            Quaternion rotacionFinal = useOriginalRotation ? origen.transform.rotation : Quaternion.identity;

            return Instantiate(prefab, origen.transform.position, rotacionFinal);
        }

        Debug.LogWarning("No se pudo spawnear. Faltan referencias en " + this.name);
        return null;
    }
}