using UnityEngine;

public class RaycastHiting : MonoBehaviour
{
    public Camera playerCamera;
    public float fireRate = 1f;
    public float damage = 20f;
    public float maxRange = 1000f;
    public int ammoCount = 10;
    public int maxAmmo = 10;
    public int availableAmmo = 50;

    private float nextTimeToFire = 0f;

    public LayerMask shootableLayers;
    void Start()
    {
        // Ensure player layer is excluded from shootable layers
        shootableLayers = ~LayerMask.GetMask("Player");
    }

    void Update()
    {
        if (Input.GetMouseButton(1) && Input.GetButton("Fire1") && Time.time >= nextTimeToFire && ammoCount > 0)
        {
            nextTimeToFire = Time.time + 1f / fireRate;
            Shoot();
        
        }
        if (Input.GetButton("Fire1") && Time.time >= nextTimeToFire && ammoCount > 0)
        {
            nextTimeToFire = Time.time + 1f / fireRate;
            Shoot();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            Reload();
        }
    }

    void Shoot()
    {
        ammoCount--;
        RaycastHit hit;

        // Get the actual start position for the ray (slightly in front of the camera)
        Vector3 rayStart = playerCamera.transform.position + playerCamera.transform.forward * 0.5f;

        // Visualize the ray in scene view
        Debug.DrawRay(rayStart, playerCamera.transform.forward * maxRange, Color.red, 2f);

        // Use the layer mask to ignore player layer
        if (Physics.Raycast(rayStart, playerCamera.transform.forward, out hit, maxRange, shootableLayers))
        {
            Debug.Log($"Hit object: {hit.transform.name} with tag: {hit.transform.tag}");

            if (hit.transform.CompareTag("Enemy"))
            {
                Enemy enemyHealth = hit.transform.GetComponent<Enemy>();
                if (enemyHealth != null)
                {
                    Debug.Log("Applying damage to enemy");
                    enemyHealth.TakeDamage(damage);
                 
                }
            }
        }
    }

    void Reload()
    {
        int ammoNeeded = maxAmmo - ammoCount;
        if (availableAmmo >= ammoNeeded)
        {
            availableAmmo -= ammoNeeded;
            ammoCount = maxAmmo;
        }
        else
        {
            ammoCount += availableAmmo;
            availableAmmo = 0;
        }
    }
}

