using UnityEngine;
using UnityEngine.AI;

public class NavMeshMouvement : MonoBehaviour
{

    private Transform targetPositionTransform;

    private NavMeshAgent agent;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        // Récupérer la Transform du GameObject "Pentagram"
        GameObject pentagram = GameObject.Find("Pentagram");
        if (pentagram != null)
        {
            targetPositionTransform = pentagram.transform;
            agent.destination = targetPositionTransform.position;
        }
        else
        {
            Debug.LogError("GameObject 'Pentagram' introuvable!");
        }
    }

}
