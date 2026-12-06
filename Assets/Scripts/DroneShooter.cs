using UnityEngine;
using UnityEngine.InputSystem;

public class DroneShooter : MonoBehaviour
{
    [SerializeField] private GameObject missilePrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float fireCooldown = 0.5f;

    private float nextFireTime;

    private void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        if (kb.spaceKey.wasPressedThisFrame && Time.time >= nextFireTime)
        {
            Fire();
            nextFireTime = Time.time + fireCooldown;
        }
    }

    private void Fire()
    {
        if (missilePrefab == null || spawnPoint == null)
        {
            Debug.LogWarning("DroneShooter: missing prefab or spawn point.");
            return;
        }

        Instantiate(missilePrefab, spawnPoint.position, spawnPoint.rotation);
        Debug.LogWarning("SHot");
    }
}