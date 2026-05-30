using UnityEngine;

public class BossAreaSensor : MonoBehaviour
{
    [SerializeField] private BossSenses bossSenses;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            bossSenses.playerTransform = other.transform;
            bossSenses.isPlayerInArea = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            bossSenses.isPlayerInArea = false;
            bossSenses.playerTransform = null;
        }
    }
}