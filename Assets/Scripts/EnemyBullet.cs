using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyBullet : MonoBehaviour
{
    [SerializeField] private float speed = 20f;
    [SerializeField] private float lifetime = 4f;
    [SerializeField] private int damage = 1;

    private void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.linearVelocity = transform.forward * speed;
        Destroy(gameObject, lifetime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy")) return;

        Debug.Log("Bullet hit: " + collision.gameObject.name);

        if (collision.gameObject.CompareTag("Player"))
        {
            Health health = collision.gameObject.GetComponentInParent<Health>();
            if (health != null) health.TakeDamage(damage);
            else Debug.LogWarning("Drone has no Health script!");
        }

        Destroy(gameObject);
    }
}