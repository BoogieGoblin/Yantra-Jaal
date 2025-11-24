using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float viewDistance = 10f;
    [SerializeField] float viewAngle = 45f;
    [SerializeField] float chasingHeight = 10f;
    [SerializeField] float chasingRadius = 25f;
    [SerializeField] float turnSpeed = 5f;
    [SerializeField] float detectionRadius = 5f; // New field for circular detection range

    [SerializeField] Transform waypoints;
    [SerializeField] float patrolSpeed = 2f;
    [SerializeField] float chaseSpeed = 5f;

    [SerializeField] List<GameObject> collectibles;
    [SerializeField] List<Transform> collectibleWaypoints;
    private Dictionary<GameObject, Transform> collectibleWaypointMap;
    private Dictionary<GameObject, string> collectibleNames;
    private int currentCollectibleWaypointIndex = 0;
    private Transform currentCollectibleWaypoints = null;
    private GameObject currentCollectible = null;
    private string currentCollectibleName = "";

    private NavMeshAgent navMeshAgent;
    private Animator animator;
    private int currentWaypointIndex = 0;

    private bool isChasing = false;
    private bool isPatrolling = true;
    private bool isSearchingCollectible = false;

    [SerializeField] AudioSource audS;
    [SerializeField] GameObject musicManager;

    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        navMeshAgent.updateRotation = false;
        navMeshAgent.autoBraking = false;

        collectibleWaypointMap = new Dictionary<GameObject, Transform>();
        collectibleNames = new Dictionary<GameObject, string>();
        for (int i = 0; i < collectibles.Count && i < collectibleWaypoints.Count; i++)
        {
            if (collectibles[i] != null && collectibleWaypoints[i] != null)
            {
                collectibleWaypointMap.Add(collectibles[i], collectibleWaypoints[i]);
                collectibleNames.Add(collectibles[i], collectibles[i].name);
            }
            else
            {
                Debug.LogWarning($"EnemyAI: Collectible or waypoint at index {i} is null. Check Inspector assignments.");
            }
        }

        if (waypoints != null && waypoints.childCount > 0)
        {
            isPatrolling = true;
            navMeshAgent.speed = patrolSpeed;
            GoToNextWaypoint();
        }
        else
        {
            Debug.LogWarning("EnemyAI: Patrol waypoints are not assigned or empty.");
        }
    }

    void Update()
    {
        float distanceToTarget = Vector3.Distance(target.position, transform.position);
        Vector3 directionToTarget = (target.position - transform.position).normalized;
        float angleToTarget = Vector3.Angle(transform.forward, directionToTarget);
        float heightDifference = Mathf.Abs(target.position.y - transform.position.y);

        bool hasLineOfSight = false;
        RaycastHit hit;
        if (Physics.Raycast(transform.position, directionToTarget, out hit, viewDistance))
        {
            if (hit.collider.CompareTag("Player"))
            {
                hasLineOfSight = true;
            }
        }

        bool isInView = distanceToTarget <= viewDistance && angleToTarget <= viewAngle && heightDifference <= chasingHeight && hasLineOfSight;
        bool isInDetectionRadius = distanceToTarget <= detectionRadius; // Check if player is within circular detection radius

        if (isInView || isInDetectionRadius) // Trigger chase if player is in view cone or detection radius
        {
            isPatrolling = false;
            isSearchingCollectible = false;
            isChasing = true;
        }
        else if (isChasing && distanceToTarget > chasingRadius)
        {
            isChasing = false;
            animator.SetBool("IsRunning", false);
            animator.SetBool("IsAttacking", false);
            StartCoroutine(ResumePatrolling());
        }
        else if (!isChasing && !isSearchingCollectible)
        {
            List<GameObject> keysToRemove = new List<GameObject>();
            foreach (var collectible in collectibleWaypointMap.Keys)
            {
                if (collectible == null)
                {
                    Transform waypoints = collectibleWaypointMap[collectible];
                    string collectibleName = collectibleNames.ContainsKey(collectible) ? collectibleNames[collectible] : "Unknown";
                    if (waypoints != null && waypoints.childCount > 0)
                    {
                        isPatrolling = false;
                        isSearchingCollectible = true;
                        currentCollectible = collectible;
                        currentCollectibleWaypoints = waypoints;
                        currentCollectibleWaypointIndex = 0;
                        currentCollectibleName = collectibleName;
           
                        GoToNextCollectibleWaypoint();
                        keysToRemove.Add(collectible);
                        break;
                    }
                    else
                    {
                        Debug.LogWarning($"EnemyAI: No valid waypoints for destroyed collectible {collectibleName}.");
                        keysToRemove.Add(collectible);
                    }
                }
            }

            foreach (var key in keysToRemove)
            {
                collectibleWaypointMap.Remove(key);
                collectibleNames.Remove(key);
            }
        }

        if (isPatrolling)
        {
            Patrol();
            audS.Stop();
            if (musicManager != null)
            {
                musicManager.GetComponent<AudioSource>().enabled = true;
            }
        }
        else if (isChasing)
        {
            EngageTarget();
        }
        else if (isSearchingCollectible)
        {
            SearchCollectibleWaypoints();
        }
    }

    void Patrol()
    {
        if (!navMeshAgent.pathPending && navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance)
        {
            GoToNextWaypoint();
        }
        else
        {
            FaceMovementDirection();
        }
    }

    void GoToNextWaypoint()
    {
        if (waypoints == null || waypoints.childCount == 0)
        {
        
            return;
        }

        animator.SetBool("isWalking", true);
        animator.SetBool("IsRunning", false);
        animator.SetBool("IsAttacking", false);
        currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.childCount;

        Transform nextWaypoint = waypoints.GetChild(currentWaypointIndex);
        navMeshAgent.speed = patrolSpeed;
        navMeshAgent.SetDestination(nextWaypoint.position);
        navMeshAgent.isStopped = false;

        FaceMovementDirection();
    }

    void GoToNextCollectibleWaypoint()
    {
        if (currentCollectibleWaypoints == null || currentCollectibleWaypoints.childCount == 0)
        {
            EndCollectibleSearch();
            return;
        }

        animator.SetBool("isWalking", false);
        animator.SetBool("IsRunning", true);
        animator.SetBool("IsAttacking", false);
        Transform nextWaypoint = currentCollectibleWaypoints.GetChild(currentCollectibleWaypointIndex);
        navMeshAgent.speed = chaseSpeed;
        navMeshAgent.SetDestination(nextWaypoint.position);
        navMeshAgent.isStopped = false;

       
        currentCollectibleWaypointIndex++;

        if (currentCollectibleWaypointIndex >= currentCollectibleWaypoints.childCount)
        {
            
            EndCollectibleSearch();
        }

        FaceMovementDirection();
    }

    void SearchCollectibleWaypoints()
    {
        if (!navMeshAgent.pathPending && navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance)
        {
            GoToNextCollectibleWaypoint();
        }
        else
        {
            FaceMovementDirection();
        }
    }

    void EndCollectibleSearch()
    {
        if (currentCollectibleWaypoints != null)
        {
            
            Destroy(currentCollectibleWaypoints.gameObject);
            collectibleWaypointMap.Remove(currentCollectible);
            collectibleNames.Remove(currentCollectible);
            currentCollectibleWaypoints = null;
            currentCollectible = null;
            currentCollectibleName = "";
        }
        isSearchingCollectible = false;
        isPatrolling = true;
        animator.SetBool("IsRunning", false);
        animator.SetBool("IsAttacking", false);
        GoToNextWaypoint();
    }

    void FaceMovementDirection()
    {
        if (navMeshAgent.velocity.sqrMagnitude > 0.1f)
        {
            Vector3 direction = navMeshAgent.velocity.normalized;
            Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * turnSpeed);
        }
    }

    IEnumerator ResumePatrolling()
    {
        animator.SetBool("IsRunning", false);
        animator.SetBool("IsAttacking", false);
        yield return new WaitForSeconds(2f);
        animator.SetBool("isWalking", true);
        isPatrolling = true;
        isSearchingCollectible = false;
        GoToNextWaypoint();
    }

    void EngageTarget()
    {
        FaceTarget();
        float distanceToTarget = Vector3.Distance(target.position, transform.position);
        
        if (distanceToTarget > navMeshAgent.stoppingDistance)
        {
            ChaseTarget();
        }
        else
        {
            AttackTarget();
        }
    }

    void ChaseTarget()
    {
        animator.SetBool("isWalking", false);
        animator.SetBool("IsRunning", true);
        animator.SetBool("IsAttacking", false);
        if (musicManager != null)
        {
            musicManager.GetComponent<AudioSource>().enabled = false;
        }

        if (!audS.isPlaying)
        {
            audS.Play();
        }

        navMeshAgent.isStopped = false;
        navMeshAgent.speed = chaseSpeed;
        navMeshAgent.SetDestination(target.position);
    }

    void AttackTarget()
    {
        animator.SetBool("isWalking", false);
        animator.SetBool("IsRunning", false);
        animator.SetBool("IsAttacking", true);
        navMeshAgent.isStopped = true;
        
        CancelInvoke("ResetAttack"); // Prevent multiple invokes
        Invoke("ResetAttack", 1f);
    }

    private void ResetAttack()
    {
        animator.SetBool("IsAttacking", false);
        navMeshAgent.isStopped = false;
        
    }

    private void FaceTarget()
    {
        Vector3 direction = (target.position - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * turnSpeed);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        int segments = 40;
        float width = viewDistance * 1.5f;
        float height = viewDistance * 0.7f;
        Vector3 prevPoint = transform.position + new Vector3(Mathf.Cos(0) * width, 0, Mathf.Sin(0) * height);
        for (int i = 1; i <= segments; i++)
        {
            float angle = (i / (float)segments) * Mathf.PI * 2;
            Vector3 newPoint = transform.position + new Vector3(Mathf.Cos(angle) * width, 0, Mathf.Sin(angle) * height);
            Gizmos.DrawLine(prevPoint, newPoint);
            prevPoint = newPoint;
        }

        Gizmos.color = Color.yellow;
        Vector3 leftLimit = Quaternion.Euler(0, -viewAngle, 0) * transform.forward;
        Vector3 rightLimit = Quaternion.Euler(0, viewAngle, 0) * transform.forward;

        Gizmos.DrawLine(transform.position, transform.position + leftLimit * viewDistance);
        Gizmos.DrawLine(transform.position, transform.position + rightLimit * viewDistance);

        // Draw circular detection radius
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}