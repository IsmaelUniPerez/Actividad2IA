using System.Collections.Generic;
using UnityEngine;
using Actividad2.StateMachine;


[CreateAssetMenu(fileName = "CoolDownAction", menuName = "StateMachine/Acciones/CoolDownAction")]
public class CooldownWrapperAction : StateAction
{
    [Tooltip("El objetivo que ejecuta esta acción (ej. 'Boss')")]
    public string nombreObjetivo = "Boss";
    [Tooltip("Tiempo en segundos de espera entre ejecuciones")]
    public float tiempoCooldown = 1f;
    [Tooltip("Lista de acciones que se ejecutarán de golpe cuando el cooldown lo permita")]
    public List<StateAction> accionesAEjecutar = new List<StateAction>();
    private Dictionary<string, float> cooldownsInternos = new Dictionary<string, float>();

    private void OnEnable()
    {
        cooldownsInternos.Clear();
    }

    public override void Execute()
    {
        if (cooldownsInternos.ContainsKey(nombreObjetivo))
        {
            if (Time.time < cooldownsInternos[nombreObjetivo])
            {
                return;
            }
        }
        if (accionesAEjecutar != null)
        {
            foreach (StateAction accion in accionesAEjecutar)
            {
                if (accion != null)
                {
                    accion.Execute();
                }
            }
        }
        cooldownsInternos[nombreObjetivo] = Time.time + tiempoCooldown;
    }
}
