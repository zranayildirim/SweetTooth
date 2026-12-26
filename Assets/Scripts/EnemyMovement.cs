using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    [Header("Target")]
    public Transform player;
    public string playerTag = "Player";   // MUST be exactly "Player"

    [Header("Movement")]
    public bool canMove = true;
    public float detectionRadius = 50f;
    public float attackRange = 2f;
    public bool faceTarget = true;

    [Header("Path Update")]
    public float repathInterval = 0.15f;

    private NavMeshAgent agent;
    private float nextRepathTime;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void OnEnable()
    {
        FindPlayer();
        if (agent != null)
            agent.stoppingDistance = attackRange;
    }

    void Update()
    {
        if (agent == null || !agent.isOnNavMesh)
            return;

        if (player == null)
        {
            FindPlayer();
            if (player == null) return;
        }

        if (!canMove)
        {
            StopAgent();
            return;
        }

        float dist = Vector3.Distance(transform.position, player.position);

        if (dist > detectionRadius)
        {
            StopAgent();
            return;
        }

        ResumeAgent();

        if (dist <= attackRange)
        {
            StopAgent();
            if (faceTarget) FacePlayer();
            return;
        }

        if (Time.time >= nextRepathTime)
        {
            nextRepathTime = Time.time + repathInterval;
            agent.SetDestination(player.position);
        }

        if (faceTarget) FacePlayer();
    }

    void FindPlayer()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
            player = p.transform;
    }

    void FacePlayer()
    {
        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f) return;

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            Quaternion.LookRotation(dir),
            Time.deltaTime * 10f
        );
    }

    void StopAgent()
    {
        if (!agent.isStopped)
            agent.isStopped = true;

        agent.velocity = Vector3.zero;
    }

    void ResumeAgent()
    {
        if (agent.isStopped)
            agent.isStopped = false;
    }

    public void SetTarget(Transform target)
    {
        player = target;
    }

    public void SetEnemyMove(bool value)
    {
        canMove = value;
        if (!value && agent.isOnNavMesh)
            StopAgent();
    }

    public void OnDeathStop()
    {
        SetEnemyMove(false);
        if (agent != null)
            agent.enabled = false;
    }
}
