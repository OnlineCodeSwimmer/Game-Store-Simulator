using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class Pedestrian : MonoBehaviour
{
    private NavMeshAgent agent;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    public void WalkTo(Vector3 destination)
    {
        agent.enabled = true;
        agent.isStopped = false;

        StartCoroutine(Walk(destination));
    }

    private IEnumerator Walk(Vector3 destination)
    {
        agent.SetDestination(destination);

        yield return null;

        while (agent.pathPending ||
               agent.remainingDistance > agent.stoppingDistance)
        {
            yield return null;
        }

        agent.enabled = false;

        PoolManager.instance.Recycle(gameObject);
    }

}
