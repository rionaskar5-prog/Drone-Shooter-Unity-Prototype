using UnityEngine;
using UnityEngine.InputSystem;

public class DroneShooter : MonoBehaviour
{
    [SerializeField] private GameObject missilePrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float fireCooldown = 0.5f;
    [SerializeField] private AudioClip shootSound;
    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField, Range(0f, 1f)] private float shootVolume = 0.8f;

    private AudioSource audioSource;
    private float nextFireTime;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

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

        if (muzzleFlash != null)
            Debug.Log("Muzzle Flashed");
            muzzleFlash.Play();

        if (shootSound != null)
            audioSource.PlayOneShot(shootSound, shootVolume);
    }
}