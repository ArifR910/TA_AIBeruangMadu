using UnityEngine;
using UnityEngine.AI;

public class TigerAI : MonoBehaviour
{
    [Header("Referensi")]
    public Transform honeyBear;
    public PengaruhPerilaku pengaruhPerilaku;
    private NavMeshAgent agent;

    [Header("Pengaturan Kecepatan")]
    public float monitorSpeed = 1f;    // Kecepatan pemantauan
    public float patrolSpeed = 3f;     // Kecepatan patroli
    public float chaseSpeed = 6f;      // Kecepatan kejar

    [Header("Jarak Deteksi")]
    public float monitorRadius = 10f;  // Jarak mulai pemantauan
    public float chaseRadius = 5f;     // Jarak mulai kejar

    [Header("Waypoint Patrol")]
    public Transform[] waypoints;
    private int currentWaypoint = 0;

    private enum AIState { Patrol, Monitor, Chase }
    private AIState currentState = AIState.Patrol;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = patrolSpeed;
    }

    void Update()
    {
        float distanceToBear = Vector3.Distance(transform.position, honeyBear.position);

        switch (currentState)
        {
            case AIState.Patrol:
                PatrolBehavior();
                UpdateThreat(pengaruhPerilaku.ancamanKecepatanSedang); // Ancaman sedang
                break;

            case AIState.Monitor:
                MonitorBehavior();
                UpdateThreat(pengaruhPerilaku.ancamanKecepatanLambat); // Ancaman rendah
                break;

            case AIState.Chase:
                ChaseBehavior();
                UpdateThreat(pengaruhPerilaku.ancamanKecepatanCepat); // Ancaman tinggi
                break;
        }

        // Update state berdasarkan jarak
        if (distanceToBear <= chaseRadius)
        {
            currentState = AIState.Chase;
        }
        else if (distanceToBear <= monitorRadius)
        {
            currentState = AIState.Monitor;
        }
        else
        {
            currentState = AIState.Patrol;
        }
    }

    void PatrolBehavior()
    {
        agent.speed = patrolSpeed;

        if (agent.remainingDistance < 1f)
        {
            currentWaypoint = (currentWaypoint + 1) % waypoints.Length;
            agent.SetDestination(waypoints[currentWaypoint].position);
        }
    }

    void MonitorBehavior()
    {
        agent.speed = monitorSpeed;
        agent.SetDestination(transform.position); // Berhenti di tempat

        // Lakukan rotasi untuk "mengamati" beruang
        Vector3 direction = (honeyBear.position - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            lookRotation,
            Time.deltaTime * 2f
        );
    }

    void ChaseBehavior()
    {
        agent.speed = chaseSpeed;
        agent.SetDestination(honeyBear.position);
    }

    void UpdateThreat(int nilaiAncaman)
    {
        pengaruhPerilaku.nilaiAncamanSaatIni = Mathf.Max(
            pengaruhPerilaku.nilaiAncamanSaatIni,
            nilaiAncaman
        );
    }

    void OnDrawGizmos()
    {
        // Tampilkan Gizmos hanya saat di editor dan tidak sedang Play Mode
        if (Application.isPlaying) return;

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, monitorRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, chaseRadius);
    }

}