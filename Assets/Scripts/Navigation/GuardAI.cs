using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class GuardAI : MonoBehaviour
{
    public enum AIState { Patrol, Chase }

    [Header("References")]
    [Tooltip("Drag the player character's Transform here.")]
    public Transform player;

    [Tooltip("Drag a few empty GameObjects here, placed around the scene as patrol points.")]
    public Transform[] waypoints;

    [Header("Vision Cone")]
    [Tooltip("How far this AI can see.")]
    public float visionRange = 10f;

    [Tooltip("The full width of the vision cone, in degrees.")]
    public float fieldOfView = 60f;

    [Tooltip("Once chasing, keep tracking the player even outside the cone, as long as they stay in range and in sight.")]
    public bool trackOutsideConeWhileChasing = true;

    [Tooltip("Height above the player's feet that the sight ray aims at.")]
    public float targetHeight = 1f;

    [Header("State Feedback")]
    [Tooltip("The renderer whose material changes with the state. Defaults to this object's own renderer.")]
    public Renderer bodyRenderer;

    [Tooltip("Material shown while patrolling.")]
    public Material patrolMaterial;

    [Tooltip("Material shown while chasing the player.")]
    public Material chaseMaterial;

    private AIState state = AIState.Patrol;
    private NavMeshAgent agent;
    private int waypointIndex;

    public AIState State => state;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (bodyRenderer == null) bodyRenderer = GetComponent<Renderer>();
    }

    private void Start()
    {
        ApplyStateMaterial();
    }

    private void Update()
    {
        AIState previous = state;
        state = CanSeePlayer() ? AIState.Chase : AIState.Patrol;
        if (state != previous) ApplyStateMaterial();

        if (state == AIState.Chase)
        {
            Chase();
        }
        else
        {
            Patrol();
        }
    }

    private void ApplyStateMaterial()
    {
        if (bodyRenderer == null) return;

        Material material = state == AIState.Chase ? chaseMaterial : patrolMaterial;
        if (material != null) bodyRenderer.sharedMaterial = material;
    }

    private void Chase()
    {
        agent.SetDestination(player.position);
    }

    private void Patrol()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        Transform target = waypoints[waypointIndex];
        agent.SetDestination(target.position);

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.5f)
        {
            waypointIndex = (waypointIndex + 1) % waypoints.Length;
        }
    }

    private bool CanSeePlayer()
    {
        if (player == null) return false;

        float distance = Vector3.Distance(transform.position, player.position);
        if (distance > visionRange) return false;

        Vector3 directionToPlayer = (player.position - transform.position).normalized;

        bool alreadyChasing = state == AIState.Chase && trackOutsideConeWhileChasing;
        float angle = Vector3.Angle(transform.forward, directionToPlayer);
        if (!alreadyChasing && angle > fieldOfView / 2f) return false;

        Vector3 eyeTarget = player.position + Vector3.up * targetHeight;
        Vector3 rayDirection = (eyeTarget - transform.position).normalized;
        if (Physics.Raycast(transform.position, rayDirection, out RaycastHit hit, visionRange, ~0, QueryTriggerInteraction.Ignore)
            && hit.transform != player && !hit.transform.IsChildOf(player))
        {
            return false;
        }

        return true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = state == AIState.Chase ? Color.red : Color.yellow;
        Gizmos.DrawWireSphere(transform.position, visionRange);

        Vector3 left = Quaternion.Euler(0f, -fieldOfView / 2f, 0f) * transform.forward;
        Vector3 right = Quaternion.Euler(0f, fieldOfView / 2f, 0f) * transform.forward;
        Gizmos.DrawLine(transform.position, transform.position + left * visionRange);
        Gizmos.DrawLine(transform.position, transform.position + right * visionRange);

        if (player != null && state == AIState.Chase)
        {
            Gizmos.DrawLine(transform.position, player.position + Vector3.up * targetHeight);
        }
    }
}
