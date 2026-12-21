using UnityEngine;
using UnityEngine.AI;

public class RangedEnemyController : EnemyController
{
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float minStrafeDuration = 1.5f;
    [SerializeField] private float maxStrafeDuration = 3.5f;

    private RangedEnemyData rangedEnemyData;
    private TargetPredictor targetPredictor;
    private float fireCooldown;
    private float strafeTimer;
    private float strafeSign = 1f;

    protected override void Awake()
    {
        base.Awake();
        rangedEnemyData = data as RangedEnemyData;
        targetPredictor = gameObject.AddComponent<TargetPredictor>();
        agent.updateRotation = false;
    }

    protected override void Update()
    {
        base.Update();

        if (fireCooldown > 0f)
        {
            fireCooldown -= Time.deltaTime;
        }

        if (player != null)
        {
            targetPredictor.Tick(player.position);

            Vector3 lookTarget = new Vector3(player.position.x, transform.position.y, player.position.z);
            transform.LookAt(lookTarget);

            if (fireCooldown <= 0f && IsInCombat && HasLineOfSight())
            {
                float dist = Vector3.Distance(transform.position, player.position);
                if (dist <= rangedEnemyData.FireRange)
                {
                    Fire();
                    fireCooldown = 1f / rangedEnemyData.FireRate;
                }
            }
        }
    }

    protected override void HandleCombat()
    {
        UpdateStrafeDirection();

        Vector3 toEnemy  = (transform.position - player.position).normalized;
        Vector3 strafeDir = Vector3.Cross(toEnemy, Vector3.up) * strafeSign;
        float dist = Vector3.Distance(transform.position, player.position);

        Vector3 moveTarget;

        if (InfluenceMap.Instance != null)
        {
            Vector3 tacticalBase = InfluenceMap.Instance.GetBestTacticalPosition(transform.position);
            moveTarget = tacticalBase + strafeDir * 2f;
        }
        else if (dist < rangedEnemyData.MinRange)
        {
            moveTarget = transform.position + toEnemy * 3f + strafeDir * 2f;
        }
        else if (dist > rangedEnemyData.PreferredRange)
        {
            moveTarget = player.position + toEnemy * rangedEnemyData.PreferredRange + strafeDir * 2f;
        }
        else
        {
            moveTarget = player.position + toEnemy * rangedEnemyData.PreferredRange + strafeDir * 3f;
        }

        SetNavDestination(moveTarget);
    }

    private void UpdateStrafeDirection()
    {
        strafeTimer -= Time.deltaTime;
        if (strafeTimer <= 0f)
        {
            strafeSign = Random.value > 0.5f ? 1f : -1f;
            strafeTimer = Random.Range(minStrafeDuration, maxStrafeDuration);
        }
    }

    private void SetNavDestination(Vector3 target)
    {
        if (NavMesh.SamplePosition(target, out NavMeshHit hit, 3f, NavMesh.AllAreas))
        {
            agent.isStopped = false;
            agent.SetDestination(hit.position);
        }
    }

    protected override bool HasLineOfSight()
    {
        if (firePoint == null) return false;
        
        Vector3 playerCenter = playerCollider != null ? playerCollider.bounds.center : player.position;
        Vector3 dir = (playerCenter - firePoint.position).normalized;
        float dist = Vector3.Distance(firePoint.position, playerCenter);

        if (Physics.Raycast(firePoint.position, dir, out RaycastHit hit, dist))
            return hit.collider.CompareTag("Player");

        return false;
    }

    private void Fire()
    {
        if (projectilePrefab == null || firePoint == null) return;

        Vector3 predictedPos = targetPredictor.PredictPosition(firePoint.position, player.position, rangedEnemyData.ProjectileSpeed);
        Vector3 dir = (predictedPos - firePoint.position).normalized;

        GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.LookRotation(dir));

        if (proj.TryGetComponent(out Projectile projectile))
            projectile.Init(dir, rangedEnemyData.ProjectileSpeed, rangedEnemyData.Damage);
    }
}
