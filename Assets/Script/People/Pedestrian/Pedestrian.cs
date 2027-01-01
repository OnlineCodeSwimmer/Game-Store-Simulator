using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;

public class Pedestrian : MonoBehaviour
{
    private NavMeshAgent agent;
    private Animator animator;


    //Avoidance Detection Variable
    private static readonly List<Pedestrian> activePedestrians = new List<Pedestrian>();
    [Header("Avoidance Detection")]
    public float detectionDistance = 5f;
    public float detectionWidth = 1.2f;
    public float detectionInterval = 0.2f;
    private Pedestrian approachingPedestrian;
    [SerializeField] private bool shouldYield;

    //Avoidance Position
    [Header("Avoidance Position")]
    public float sideStepDistance = 1.2f;
    public float forwardStepDistance = 2.5f;
    public float sampleRadius = 0.2f;
    [SerializeField] private bool hasAvoidancePosition;
    [SerializeField] private Vector3 avoidancePosition;

    //Yield Execution Variable
    [Header("Avoidance Execution")]
    public float avoidanceArrivalDistance = 0.3f;
    public float maxAvoidanceTime = 2f;
    public float avoidanceCooldown = 1f;
    [SerializeField] private bool isYielding;
    private Vector3 originalDestination;
    private bool originalAutoBraking;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        activePedestrians.Add(this);
    }

    private void OnDisable()
    {
        activePedestrians.Remove(this);
        approachingPedestrian = null;
        shouldYield = false;
        hasAvoidancePosition = false;
        avoidancePosition = Vector3.zero;
        isYielding = false;
        originalDestination = Vector3.zero;
    }

    public void WalkTo(Vector3 destination)
    {
        originalDestination = destination;
        agent.enabled = true;
        agent.avoidancePriority = Random.Range(51, 100);
        agent.isStopped = false;
        originalAutoBraking = agent.autoBraking;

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

        while (isYielding || agent.pathPending || agent.remainingDistance > agent.stoppingDistance || agent.pathStatus != NavMeshPathStatus.PathComplete)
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
        StartCoroutine(DetectionLoop());
    }




    private void UpdateWalkAnimation()
        {
            float speed = agent.enabled && agent.isOnNavMesh ? agent.velocity.magnitude : 0f;
            animator.SetFloat("MoveSpeed", speed);
        }

    public void ReturnToPool()
    {
        agent.autoBraking = originalAutoBraking;
        agent.ResetPath();
        agent.enabled = false;
        PoolManager.instance.Recycle(gameObject);
    }

    //Related to Redestrian Avoidance Detection
    private IEnumerator DetectionLoop()
    {
        WaitForSeconds interval = new WaitForSeconds(detectionInterval);
        WaitForSeconds cooldown = new WaitForSeconds(avoidanceCooldown);

        while (true)
        {
            yield return interval;
            DetectApproachingPedestrian();
            shouldYield = CheckYieldPriority();
            FindAvoidancePosition();

            if (shouldYield && hasAvoidancePosition)
            {
                yield return ExecuteYield();
                yield return cooldown;
            }
        }
    }

    private void DetectApproachingPedestrian()
    {
        approachingPedestrian = null;
        float closestDistance = detectionDistance;
        Vector3 forward = transform.forward;

        foreach (Pedestrian other in activePedestrians)
        {
            if (other == this)
            {
                continue;
            }

            Vector3 offset = other.transform.position - transform.position;
            offset.y = 0f;
            float distance = offset.magnitude;

            if (distance >= closestDistance)
            {
                continue;
            }

            if (Vector3.Dot(forward, offset) <= 0f)
            {
                continue;
            }

            if (Vector3.Dot(forward, other.transform.forward) > -0.7f)
            {
                continue;
            }

            float lateralDistance = Mathf.Abs(Vector3.Dot(transform.right, offset));

            if (lateralDistance > detectionWidth)
            {
                continue;
            }

            approachingPedestrian = other;
            closestDistance = distance;
        }
    }

    private bool CheckYieldPriority()
    {
        if (approachingPedestrian == null)
        {
            return false;
        }

        int myPriority = agent.avoidancePriority;
        int otherPriority = approachingPedestrian.agent.avoidancePriority;

        if (myPriority == otherPriority)
        {
            int myIndex = activePedestrians.IndexOf(this);
            int otherIndex = activePedestrians.IndexOf(approachingPedestrian);

            return myIndex > otherIndex;
        }

        return myPriority > otherPriority;
    }

    //Yield Route Checking
    private bool TryGetAvoidancePosition(Vector3 direction)
    {
        Vector3 targetPosition = transform.position + direction * sideStepDistance + transform.forward * forwardStepDistance;
        int walkableMask = 1 << NavMesh.GetAreaFromName("Walkable");

        if (!NavMesh.SamplePosition(targetPosition, out NavMeshHit hit, sampleRadius, walkableMask))
        {
            return false;
        }

        if (NavMesh.Raycast(transform.position, hit.position, out NavMeshHit blockHit, walkableMask))
        {
            return false;
        }

        foreach (Pedestrian other in activePedestrians)
        {
            if (other == this)
            {
                continue;
            }

            float distance = Vector3.Distance(hit.position, other.transform.position);

            if (distance < agent.radius + other.agent.radius)
            {
                return false;
            }
        }

        avoidancePosition = hit.position;
        return true;
    }

    private void FindAvoidancePosition()
    {
        hasAvoidancePosition = false;
        avoidancePosition = Vector3.zero;

        if (!shouldYield)
        {
            return;
        }

        hasAvoidancePosition = TryGetAvoidancePosition(transform.right) || TryGetAvoidancePosition(-transform.right);
    }

    //Yield Execution
    private IEnumerator ExecuteYield()
    {
        isYielding = true;
        agent.autoBraking = false;
        float endTime = Time.time + maxAvoidanceTime;

        if (agent.SetDestination(avoidancePosition))
        {
            yield return null;

            while (Time.time < endTime)
            {
                if (!agent.pathPending && (agent.pathStatus != NavMeshPathStatus.PathComplete || agent.remainingDistance <= avoidanceArrivalDistance))
                {
                    break;
                }

                yield return null;
            }
        }

        agent.autoBraking = originalAutoBraking;
        agent.SetDestination(originalDestination);
        yield return null;

        isYielding = false;
        shouldYield = false;
        hasAvoidancePosition = false;
        avoidancePosition = Vector3.zero;
        approachingPedestrian = null;
    }
}

