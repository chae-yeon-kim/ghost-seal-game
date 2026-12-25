using System.Collections;
using UnityEngine;
using UnityEngine.AI;

// A ghost that chases the player once they come close enough.
public class EnemyController : MonoBehaviour
{
    public Transform target;
    public GameController GameManager;
    public NavMeshAgent agent;

    public float enemyMoveSpeed;
    public float chaseDistance;

    private float nextPathTime;

    private void Awake()
    {
        Time.timeScale = 1f;

        GameManager = GameObject.Find("GameManager").GetComponent<GameController>();
        agent = GetComponent<NavMeshAgent>();

        // Speed is set per ghost in the Inspector.
        agent.speed = enemyMoveSpeed;
        chaseDistance = 22f;
        target = null;

        InvokeRepeating(nameof(UpdateTarget), 0f, 0.25f);
    }

    // In WebGL the agent can start before the NavMesh is ready, so retry until it connects.
    private IEnumerator Start()
    {
        for (int i = 0; i < 20 && !agent.isOnNavMesh; i++)
        {
            agent.enabled = false;
            yield return new WaitForSecondsRealtime(0.25f);
            agent.enabled = true;
        }

        // Position is applied in LateUpdate instead.
        agent.updatePosition = false;
    }

    private void UpdateTarget()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.transform.position);
        if (distance <= chaseDistance)
        {
            target = player.transform;
        }
    }

    private void Update()
    {
        if (target == null) return;

        // Turn toward the player.
        Vector3 dir = target.position - transform.position;
        if (dir != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
        }

        // Refresh the path a few times per second instead of every frame.
        if (Time.time >= nextPathTime && agent.isActiveAndEnabled
            && agent.isOnNavMesh && !agent.pathPending)
        {
            nextPathTime = Time.time + 0.1f;
            agent.SetDestination(target.position);
        }
    }

    // Runs last, so nothing can pull the ghost back.
    private void LateUpdate()
    {
        if (!agent.updatePosition && agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            transform.position = agent.nextPosition;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Player")
        {
            // One touch ends the game.
            GameManager.HP = -1;
        }
    }
}
