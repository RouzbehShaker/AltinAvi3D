using UnityEngine;
using UnityEngine.AI;

public class DroneNPC : MonoBehaviour
{
    public Transform[] patrolPoints;
    public Transform player;
    public GameManager manager;
    public float patrolSpeed = 3f;
    public float chaseSpeed = 4.5f;
    public float chaseRange = 6f;

    private NavMeshAgent agent;
    private int currentPoint = 0;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (manager != null && manager.isGameOver)
        {
            agent.isStopped = true;
            return;
        }

        if (player == null || patrolPoints.Length == 0)
        {
            return;
        }

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= chaseRange)
        {
            agent.speed = chaseSpeed;
            agent.SetDestination(player.position);
        }
        else
        {
            agent.speed = patrolSpeed;
            Vector3 pointPos = patrolPoints[currentPoint].position;
            agent.SetDestination(pointPos);

            float distToPoint = Vector3.Distance(
                new Vector3(transform.position.x, 0f, transform.position.z),
                new Vector3(pointPos.x, 0f, pointPos.z)
            );

            if (distToPoint < 1f)
            {
                currentPoint = (currentPoint + 1) % patrolPoints.Length;
            }
        }
    }
}