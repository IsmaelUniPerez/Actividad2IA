using UnityEngine;
using Actividad2.StateMachine;

[CreateAssetMenu(fileName = "Accion_Spawn", menuName = "StateMachine/Acciones/SpawnObject")]
public class SpawnAction : StateAction
{
    [Tooltip("El Prefab que quieres hacer aparecer (ej. un esbirro o una magia)")]
    public GameObject prefab;

    [Tooltip("El objeto del que saldrá (ej. 'Boss' o 'PuntoSpawn')")]
    public string spawnTargetName;

    public override void Execute()
    {
        Spawn();
    }

    // Lo hacemos 'protected' para que la clase hija pueda usar este mismo código
    protected GameObject Spawn()
    {
        GameObject origen = GameObject.Find(spawnTargetName);
        if (origen != null && prefab != null)
        {
            // Instantiate crea el objeto en la posición del origen más el offset
            return Instantiate(prefab, origen.transform.position, Quaternion.identity);
        }

        Debug.LogWarning("No se pudo spawnear. Faltan referencias en " + this.name);
        return null;
    }
}