using UnityEngine;

public class Rifle : MonoBehaviour
{
    [Header("Rifle Settings")]
    public Camera playerCamera;
    public float damage = 10f;
    public float shootingRange = 100f;
    public float fireRate = 30f;
    private float nextTimeToShoot = 0f;

    [Header("Layer Settings")]
    public LayerMask shootableLayers; // Set this in inspector to everything except Player layer

    [Header("Effects")]
    public ParticleSystem muzzleSpark;
    public ParticleSystem muzzleSpark2;
    public Animator animator;
    public GameObject goreEffect;
    public AudioSource gunSource;
    public AudioClip gunShot;

    // Optional: Adjust raycast start position
    public float raycastOffset = 0.5f; // Distance in front of camera to start raycast

    void Start()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        // Verify layer mask setup
        Debug.Log($"Shooting Layer Mask: {shootableLayers.value}");
    }

    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            animator.SetBool("isFiring", true);
            if (!gunSource.isPlaying)
            {
                gunSource.clip = gunShot;
                gunSource.loop = true;
                gunSource.Play();
            }
            Shoot();
        }
        else if (Input.GetButton("Fire1") && Time.time >= nextTimeToShoot)
        {
            nextTimeToShoot = Time.time + 1f / fireRate;
            Shoot();
        }
        else if (Input.GetButtonUp("Fire1")) // Fix: Stop shooting when button is released
        {
            animator.SetBool("isFiring", false);
            gunSource.loop = false;
            gunSource.Stop(); // Stop sound when releasing button

            if (muzzleSpark.isPlaying) muzzleSpark.Stop();
            if (muzzleSpark2.isPlaying) muzzleSpark2.Stop();
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            animator.SetTrigger("roar"); // Ensure you have a trigger named "Roar" in the Animator
            audiomanager.instance.PlaySFX(audiomanager.instance.roarSound);
        }

        // Play another animation when 'T' is pressed
        if (Input.GetKeyDown(KeyCode.T))
        {
            animator.SetTrigger("flipKick"); // Replace with the actual animation trigger name
        }
    }

    void Shoot()
    {
        if (!muzzleSpark.isPlaying) muzzleSpark.Play();
        if (!muzzleSpark2.isPlaying) muzzleSpark2.Play();

        // Calculate start position slightly in front of camera
        Vector3 rayStart = playerCamera.transform.position + playerCamera.transform.forward * raycastOffset;

        Debug.DrawRay(rayStart, playerCamera.transform.forward * shootingRange, Color.red, 1f);

        RaycastHit hitInfo;
        if (Physics.Raycast(rayStart, playerCamera.transform.forward, out hitInfo, shootingRange, shootableLayers))
        {
            Debug.Log($"=== SHOT DETAILS ===");
            Debug.Log($"Hit object: {hitInfo.transform.name}");
            Debug.Log($"Hit point: {hitInfo.point}");
            Debug.Log($"Object layer: {LayerMask.LayerToName(hitInfo.transform.gameObject.layer)}");

            Enemy enemy = hitInfo.transform.GetComponent<Enemy>();
            if (enemy != null)
            {
                Debug.Log($"<color=green>ENEMY HIT!</color> Dealing {damage} damage");
                enemy.TakeDamage(damage);
            }
        }
    }
}