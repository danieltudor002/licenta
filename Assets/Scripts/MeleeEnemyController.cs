using UnityEngine;

public class MeleeEnemyController : EnemyController
{
    private MeleeEnemyData melee;
    private float attackCooldown;

    protected override void Awake()
    {
        base.Awake();
        melee = data as MeleeEnemyData;
    }

    protected override void Update()
    {
        base.Update();

        if (attackCooldown > 0f)
        {
            attackCooldown -= Time.deltaTime;
        }
    }

    protected override void HandleCombat()
    {        
        agent.SetDestination(player.position);

        if (attackCooldown > 0f) return;

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist > melee.AttackRange) return;

        playerDamageable?.TakeDamage(melee.Damage);
        attackCooldown = 1f / melee.AttackRate;
    }
}