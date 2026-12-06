using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Missile : MonoBehaviour
{
    [SerializeField] private float speed = 30f;
    [SerializeField] private float lifetime = 5f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float explosionRadius = 3f;
    [SerializeField] private GameObject explosionPrefab;

    private Rigidbody rb;
    private bool exploded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    private void Start()
    {
        rb.linearVelocity = transform.forward * speed;
        Destroy(gameObject, lifetime);   // cleanup if it hits nothing
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (exploded) return;
        if (collision.gameObject.CompareTag("Player")) return;   // ignore the drone itself
        Explode();
    }

    private void Explode()
    {
        exploded = true;

        if (explosionPrefab != null)
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);

        // Damage everything near the impact
        Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius);
        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Target") || hit.CompareTag("Enemy"))
            {
                Health health = hit.GetComponentInParent<Health>();
                if (health != null) health.TakeDamage(damage);
            }
        }

        Destroy(gameObject);
    }
}