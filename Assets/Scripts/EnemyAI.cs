using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    [Header("Patrol")]
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float waypointTolerance = 1f;
    [SerializeField] private float waitTime = 1f;

    [Header("Detection")]
    [SerializeField] private float detectionRange = 15f;
    [SerializeField] private float loseSightRange = 20f;
    [SerializeField] private LayerMask obstacleMask = ~0;   // used for line-of-sight check

    [Header("Attack")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 1f;           // seconds between shots
    [SerializeField] private float turnSpeed = 8f;

    [SerializeField] private AudioClip shootSound;

    private enum State { Patrol, Attack }
    private State state = State.Patrol;

    private NavMeshAgent agent;
    private Transform player;
    private int waypointIndex;
    private float waitTimer;
    private float nextFireTime;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;

        if (waypoints.Length > 0)
            agent.SetDestination(waypoints[0].position);
    }

    private void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        switch (state)
        {
            case State.Patrol:
                Patrol();
                if (distance <= detectionRange && CanSeePlayer())
                    EnterAttack();
                break;

            case State.Attack:
                Attack();
                if (distance > loseSightRange)
                    EnterPatrol();
                break;
        }
    }

    // ---------- Patrol ----------
    private void Patrol()
    {
        if (waypoints.Length == 0) return;

        if (!agent.pathPending && agent.remainingDistance <= waypointTolerance)
        {
            waitTimer += Time.deltaTime;
            if (waitTimer >= waitTime)
            {
                waitTimer = 0f;
                waypointIndex = (waypointIndex + 1) % waypoints.Length;
                agent.SetDestination(waypoints[waypointIndex].position);
            }
        }
    }

    private void EnterPatrol()
    {
        state = State.Patrol;
        agent.isStopped = false;
        if (waypoints.Length > 0)
            agent.SetDestination(waypoints[waypointIndex].position);
    }

    // ---------- Attack ----------
    private void EnterAttack()
    {
        state = State.Attack;
        agent.isStopped = true;   // stop patrolling
    }

    private void Attack()
    {
        // Aim at the drone (rotate on Y only)
        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.01f)
        {
            Quaternion look = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, turnSpeed * Time.deltaTime);
        }

        // Shoot
        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    private void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;

        Vector3 aimDir = (player.position - firePoint.position).normalized;
        Instantiate(bulletPrefab, firePoint.position, Quaternion.LookRotation(aimDir));

        if (shootSound != null)
            AudioSource.PlayClipAtPoint(shootSound, firePoint.position, 0.7f);
    }

    // ---------- Detection ----------
    private bool CanSeePlayer()
    {
        Vector3 origin = transform.position + Vector3.up * 1.5f;
        Vector3 dir = player.position - origin;

        if (Physics.Raycast(origin, dir.normalized, out RaycastHit hit, detectionRange, obstacleMask))
            return hit.transform.CompareTag("Player") || hit.transform.root.CompareTag("Player");

        return false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}