using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float lifeTime = 5f;
    [SerializeField] private LayerMask hitMask = ~0;

    private Vector3 direction;
    private float speed;
    private float damage;

    public void Init(Vector3 dir, float spd, float dmg)
    {
        direction = dir;
        speed = spd;
        damage = dmg;

        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        float moveDistance = speed * Time.deltaTime;
        
        if (Physics.Raycast(transform.position, direction, out RaycastHit hit, moveDistance, hitMask))
        {
            if (hit.collider.TryGetComponent(out IDamageable target))
            {
                target.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
        else
        {
            transform.position += direction * moveDistance;
        }
    }
}