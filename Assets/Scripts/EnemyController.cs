using UnityEngine;
using System;

public abstract class EnemyController : MonoBehaviour
{
    [SerializeField] protected EnemyData data;
    protected UnityEngine.AI.NavMeshAgent agent;
    protected Health health;
    protected Transform player;
    protected IDamageable playerDamageable;
    protected Collider playerCollider;
    
    private enum State { Patrol, Combat, Search }
    [SerializeField] private State currentState;

    private Vector3 lastKnownPlayerPos;

    private Vector3 patrolTarget;
    private float patrolWaitTimer;
    private bool patrolWaiting;

    protected abstract void HandleCombat();
    protected bool HasLoS { get; private set; }
    protected bool IsInCombat => currentState == State.Combat;

    public bool IsDead => health != null && health.CurrentHealth <= 0f;
    public static event Action OnEnemyDeath;
    
    protected virtual void Awake()
    {
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        health = GetComponent<Health>();
        
        health.OnDeath += Die;
        health.OnHealthChanged += HandleDamageTaken;

        TryFindPlayer();

        agent.speed = data.MoveSpeed;
    }

    protected virtual void Update()
    {
        if (player == null)
        {
            TryFindPlayer();
            return;
        }
        UpdateState();
        ExecuteState();
    }

    protected virtual void OnDestroy()
    {
        if (health != null)
        {
            health.OnDeath -= Die;
            health.OnHealthChanged -= HandleDamageTaken;
        }
    }

    private void TryFindPlayer()
    {
        if (GameManager.Instance != null && GameManager.Instance.PlayerTransform != null)
        {
            player = GameManager.Instance.PlayerTransform;
            playerDamageable = player.GetComponent<IDamageable>();
            playerCollider = player.GetComponent<Collider>();
        }
    }

    private void UpdateState()
    {
        HasLoS = HasLineOfSight();

        switch (currentState)
        {
            case State.Patrol:
                if (HasLoS)
                {
                    currentState = State.Combat;
                }
                break;
            case State.Combat:
                if (HasLoS)
                {
                    lastKnownPlayerPos = player.position;
                }
                else
                {
                    currentState = State.Search;
                }
                break;
            case State.Search:
                if (HasLoS)
                {
                    currentState = State.Combat;
                }
                else if (!agent.pathPending && agent.remainingDistance < 1f)
                {
                    currentState = State.Patrol;
                }
                break;
        }
    }

    private void ExecuteState()
    {
        if (agent == null || !agent.enabled || !agent.isOnNavMesh) return;

        switch (currentState)
        {
            case State.Patrol:
                DoPatrol();
                break;
            case State.Combat:
                agent.isStopped = false;
                HandleCombat();
                break;
            case State.Search:
                agent.isStopped = false;
                agent.SetDestination(lastKnownPlayerPos);
                break;
        }
    }

    private void DoPatrol()
    {
        if (patrolWaiting)
        {
            patrolWaitTimer -= Time.deltaTime;

            if (patrolWaitTimer <= 0f)
            {
                patrolWaiting = false;
            }

            return;
        }

        if (patrolTarget == Vector3.zero || Vector3.Distance(transform.position, patrolTarget) < 1f)
        {
            float radius = DifficultyManager.Instance.EnemyPatrolRadius;
            Vector2 rnd = UnityEngine.Random.insideUnitCircle.normalized * UnityEngine.Random.Range(3f, radius);
            Vector3 candidate = transform.position + new Vector3(rnd.x, 0f, rnd.y);

            if (UnityEngine.AI.NavMesh.SamplePosition(candidate, out UnityEngine.AI.NavMeshHit hit, 3f, UnityEngine.AI.NavMesh.AllAreas))
            {
                patrolTarget = hit.position;
                agent.isStopped = false;
                agent.SetDestination(patrolTarget);
            }

            return;
        }

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            patrolWaiting = true;
            patrolWaitTimer = DifficultyManager.Instance.EnemyPatrolWaitTime;
            agent.isStopped = true;
        }
    }

    private void HandleDamageTaken(float damage)
    {
        if (player != null && (currentState == State.Patrol || currentState == State.Search))
        {
            currentState = State.Combat;
        }
    }

    protected virtual bool HasLineOfSight()
    {
        if (player == null) return false;

        Vector3 origin = transform.position + Vector3.up * 1f;
        Vector3 target = (playerCollider != null)
            ? playerCollider.bounds.center
            : player.position + Vector3.up * 1f;
        
        Vector3 dir = (target - origin).normalized;
        float dist = Vector3.Distance(origin, target);

        if (Physics.Raycast(origin, dir, out RaycastHit hit, dist))
        {
            return hit.collider.CompareTag("Player");
        }

        return false;
    }

    protected virtual void Die()
    {
        OnEnemyDeath?.Invoke();
        agent.enabled = false;
        GetComponent<Collider>().enabled = false;
        Destroy(gameObject);
    }
}