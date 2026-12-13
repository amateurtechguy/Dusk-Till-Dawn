
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class EnemyAI : MonoBehaviour
{
    public NavMeshAgent ai;
    public Animator aiAnim;
    public Transform player;
    public float walkSpeed = 2.8f;
    public float chaseSpeed = 6.5f;
    public float wanderRadius = 25f;
    public float minIdleTime = 0.5f;
    public float maxIdleTime = 1.5f;
    public float sightDistance = 30f;
    public float catchDistance = 2f;
    public float minChaseTime = 12f;
    public float maxChaseTime = 20f;
    public float jumpscareTime = 2f;
    public AudioSource jumpscareSound;
    public float jumpscareAnimationLength = 2.5f;
    public float searchWaitTime = 3f;
    public Vector3 rayCastOffset = new Vector3(0, 1.5f, 0);
    public string deathScene;
    public bool walking;
    public bool chasing;
    Vector3 dest;
    Vector3 lastSeenPosition;
    float chaseTimer;
    float idleTime;
    bool waiting;
    bool attacking;
    bool investigating;
    void Start()
    {
        if (ai == null)
            ai = GetComponent<NavMeshAgent>();
        if (ai == null || !ai.isOnNavMesh)
        {
            Debug.LogError("Enemy has no working NavMeshAgent or is not on the NavMesh!");
            enabled = false;
            return;
        }
        walking = true;
        PickDestination();
    }
    void Update()
    {
        if (player == null || attacking)
            return;
        bool canSee = CanSeePlayer();
        if (canSee)
        {
            lastSeenPosition = player.position;
            chaseTimer = Mathf.Max(chaseTimer, Random.Range(minChaseTime, maxChaseTime));
            if (!chasing)
            {
                chasing = true;
                walking = false;
                waiting = false;
                investigating = false;
                ai.isStopped = false;
                SetAnimation("sprint");
            }
        }
        if (chasing)
        {
            ai.speed = chaseSpeed;
            ai.isStopped = false;
            ai.SetDestination(lastSeenPosition);
            float distance = Vector3.Distance(transform.position, player.position);
            if (distance <= catchDistance)
            {
                StartCoroutine(Jumpscare());
                return;
            }
            if (!canSee)
            {
                chaseTimer -= Time.deltaTime;
                if (chaseTimer <= 0)
                {
                    chasing = false;
                    investigating = true;
                    ai.SetDestination(lastSeenPosition);
                    ai.speed = walkSpeed;
                    walking = true;
                    SetAnimation("walk");
                }
            }
            return;
        }
        if (walking)
        {
            ai.speed = walkSpeed;
            if (!ai.pathPending && ai.remainingDistance <= ai.stoppingDistance + 0.2f)
            {
                walking = false;
                waiting = true;
                ai.isStopped = true;
                SetAnimation("idle");
                if (investigating)
                {
                    investigating = false;
                    idleTime = searchWaitTime;
                }
                else
                {
                    idleTime = Random.Range(minIdleTime, maxIdleTime);
                }
                StartCoroutine(StayIdle());
            }
        }
    }
    bool CanSeePlayer()
    {
        Vector3 origin = transform.position + rayCastOffset;
        Vector3 target = player.position + Vector3.up;
        Vector3 direction = (target - origin).normalized;
        RaycastHit[] hits = Physics.RaycastAll(
            origin,
            direction,
            sightDistance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Collide
        );
        float closestDistance = Mathf.Infinity;
        RaycastHit closestHit = new RaycastHit();
        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.transform == transform ||
                hit.collider.transform.IsChildOf(transform))
                continue;
            if (hit.distance < closestDistance)
            {
                closestDistance = hit.distance;
                closestHit = hit;
            }
        }
        if (closestDistance == Mathf.Infinity)
            return false;
        Transform hitTransform = closestHit.collider.transform;
        if (hitTransform == player ||
            hitTransform.IsChildOf(player) ||
            hitTransform.root == player.root)
        {
            return true;
        }
        return false;
    }
    void PickDestination()
    {
        if (!ai.isOnNavMesh)
            return;
        for (int i = 0; i < 15; i++)
        {
            Vector3 randomPosition = transform.position +
                Random.insideUnitSphere * wanderRadius;
            NavMeshHit hit;
            if (NavMesh.SamplePosition(
                randomPosition,
                out hit,
                wanderRadius,
                NavMesh.AllAreas))
            {
                dest = hit.position;
                ai.isStopped = false;
                ai.speed = walkSpeed;
                ai.SetDestination(dest);
                walking = true;
                waiting = false;
                SetAnimation("walk");
                return;
            }
        }
        walking = false;
        waiting = true;
        idleTime = 1f;
        StartCoroutine(StayIdle());
    }
    IEnumerator StayIdle()
    {
        yield return new WaitForSeconds(idleTime);
        if (!chasing && !attacking)
        {
            waiting = false;
            ai.isStopped = false;
            PickDestination();
        }
    }
    void SetAnimation(string animation)
    {
        if (aiAnim == null)
            return;
        aiAnim.ResetTrigger("walk");
        aiAnim.ResetTrigger("idle");
        aiAnim.ResetTrigger("sprint");
        aiAnim.ResetTrigger("jumpscare");
        aiAnim.SetTrigger(animation);
    }
        IEnumerator Jumpscare()
    {
        attacking = true;
        chasing = false;
        walking = false;
        waiting = false;
        ai.isStopped = true;
        ai.ResetPath();
        ai.velocity = Vector3.zero;
        ai.updatePosition = false;
        ai.updateRotation = false;
        MonoBehaviour[] playerScripts = player.GetComponentsInParent<MonoBehaviour>();
        foreach (MonoBehaviour script in playerScripts)
        {
            if (script != null && script != this)
                script.enabled = false;
        }
        Rigidbody playerRb = player.GetComponent<Rigidbody>();
        if (playerRb != null)
        {
            playerRb.linearVelocity = Vector3.zero;
            playerRb.angularVelocity = Vector3.zero;
            playerRb.isKinematic = true;
        }
        CharacterController controller = player.GetComponent<CharacterController>();
        if (controller != null)
            controller.enabled = false;
        Vector3 direction = player.position - transform.position;
        direction.y = 0;
        if (direction != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(direction);
        SetAnimation("jumpscare");
        if (jumpscareSound != null)
            jumpscareSound.Play();
        yield return new WaitForSeconds(jumpscareAnimationLength);
        SceneManager.LoadScene(deathScene);
    }
}
