using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class ChasePlayer : MonoBehaviour
{
    [Header("Target")]
    [Tooltip("The player character's Transform. The agent walks toward its position.")]
    public Transform player;

    [Header("Behaviour")]
    [Tooltip("Seconds between path updates. 0 updates every frame.")]
    public float repathInterval = 0.2f;

    [Tooltip("Stop chasing when the player is further than this. 0 means always chase.")]
    public float chaseRange = 0f;

    private NavMeshAgent agent;
    private float nextRepathTime;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        if (player == null)
        {
            GameObject found = GameObject.FindGameObjectWithTag("Player");
            if (found != null) player = found.transform;
        }
    }

    private void Update()
    {
        if (player == null || !agent.isOnNavMesh) return;
        if (Time.time < nextRepathTime) return;

        nextRepathTime = Time.time + repathInterval;

        bool inRange = chaseRange <= 0f || Vector3.Distance(transform.position, player.position) <= chaseRange;
        if (inRange)
        {
            agent.SetDestination(player.position);
        }
        else if (agent.hasPath)
        {
            agent.ResetPath();
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (chaseRange <= 0f) return;

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
    }
}
