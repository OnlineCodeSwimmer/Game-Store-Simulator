using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using Unity.VisualScripting;

public class Pedestrian : MonoBehaviour
{
    private NavMeshAgent agent;
    private Animator animator;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    public void WalkTo(Vector3 destination)
    {
        agent.enabled = true;
        agent.isStopped = false;

        StartCoroutine(Walk(destination));
    }


    private void Update()
    {
        UpdateWalkAnimation();
    }
    private IEnumerator Walk(Vector3 destination)
    {
        agent.SetDestination(destination);

        yield return null;

        while (agent.pathPending ||agent.remainingDistance > agent.stoppingDistance)
        {
            yield return null;
        }

        ReturnToPool();

    }



    public void SpawnAndWalk(Vector3 startPosition, Quaternion startRotation, Vector3 destination)
    {
        agent.enabled = false;

        transform.SetParent(null, true);
        transform.SetPositionAndRotation(startPosition, startRotation);
        WalkTo(destination);
    }




    private void UpdateWalkAnimation()
        {
            float speed = agent.enabled && agent.isOnNavMesh ? agent.velocity.magnitude : 0f;
            animator.SetFloat("MoveSpeed", speed);
        }

    public void ReturnToPool()
    {
        agent.ResetPath();
        agent.enabled = false;
        PoolManager.instance.Recycle(gameObject);
    }


}

