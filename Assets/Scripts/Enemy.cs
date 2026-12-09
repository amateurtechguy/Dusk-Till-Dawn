using UnityEngine;
using UnityEngine.AI;
public class Monster : MonoBehaviour
{
    public Transform player;
    public Transform[] points;
    public LayerMask walls;
    public float sightRange = 15f;
    public float fov = 100f;
    public float walkSpeed = 2f;
    public float runSpeed = 5f;
    public float forgetTime = 3f;
    NavMeshAgent agent;
    int cur = 0;
    bool chasing = false;
    float lostTimer = 0;
    Vector3 lastSeen;
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (player == null)
            player = GameObject.FindWithTag("Player").transform;
        agent.speed = walkSpeed;
        if (points.Length > 0)
            agent.SetDestination(points[0].position);
    }
    void Update()
    {
        bool sees = SeesPlayer();
        if (sees)
        {
            chasing = true;
            lostTimer = 0;
            lastSeen = player.position;
            agent.speed = runSpeed;
            agent.SetDestination(player.position);
            if (Vector3.Distance(transform.position, player.position) < 1.5f)
            {
                Debug.Log("got you");
            }
        }
        else if (chasing)
        {
            lostTimer += Time.deltaTime;
            agent.SetDestination(lastSeen);
            if (lostTimer > forgetTime)
            {
                chasing = false;
                agent.speed = walkSpeed;
                NextPoint();
            }
        }
        else
        {
            if (points.Length > 0 && !agent.pathPending && agent.remainingDistance < 0.5f)
                NextPoint();
        }
    }
    bool SeesPlayer()
    {
        Vector3 eyes = transform.position + Vector3.up * 1.6f;
        Vector3 dir = (player.position + Vector3.up) - eyes;
        if (dir.magnitude > sightRange) return false;
        if (Vector3.Angle(transform.forward, dir) > fov / 2) return false;
        if (Physics.Raycast(eyes, dir.normalized, dir.magnitude, walls)) return false;
        return true;
    }
    void NextPoint()
    {
        if (points.Length == 0) return;
        cur++;
        if (cur >= points.Length) cur = 0;
        agent.SetDestination(points[cur].position);
    }
}