using UnityEngine;
using UnityEngine.AI;

public class NavMeshMouvement : MonoBehaviour
{

    private NavMeshAgent agent;

    private void Awake()
    {
        //on récupère l'agent du pnj
        agent = GetComponent<NavMeshAgent>();
    }

    //fonction public qui permet de définir la destination du pnj
    public void SetDestination(Vector3 destination)
    {
        //on donne sa destination à l'agent pour qu'il se déplace vers elle
        agent.destination = destination;
    }

    //fonction public pour définir la vitesse du pnj
    public void SetSpeed(float speed)
    {
        agent.speed = speed;
    }

}
