using UnityEngine;
using System.Collections;

public class MiniGun : MonoBehaviour
{
    [Header("Bullet Settings")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 3f; // Adjusted to shoot slower
    public float bulletSpeed = 20f;

    [Header("Muzzle Flash Settings")]
    public GameObject[] muzzleFlashes; // Assign all 4 MuzzleFlashQuads in Inspector

    private bool isShooting = false;
    private float fireTimer = 0f;

    void Start()
    {
        // Disable all muzzle flashes at start
        foreach (GameObject flash in muzzleFlashes)
        {
            if (flash != null)
                flash.SetActive(false);
        }
    }

    void Update()
    {
        if (!isShooting) return;

        fireTimer += Time.deltaTime;

        if (fireTimer >= 1f / fireRate)
        {
            Fire();
            fireTimer = 0f;
        }
    }

    void Fire()
    {
        // Spawn and shoot bullet
        if (bulletPrefab != null && firePoint != null)
        {
            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            Rigidbody rb = bullet.GetComponent<Rigidbody>();
            if (rb != null)
                rb.linearVelocity = firePoint.forward * bulletSpeed;

            Destroy(bullet, 5f); // Destroy bullet after 5 seconds
        }

        // Show muzzle flashes
        ShowMuzzleFlash();
    }

    void ShowMuzzleFlash()
    {
        foreach (GameObject flash in muzzleFlashes)
        {
            if (flash != null)
            {
                flash.SetActive(true);
                flash.transform.LookAt(Camera.main.transform); // Face the main camera
            }
        }

        StartCoroutine(HideMuzzleFlash());
    }

    IEnumerator HideMuzzleFlash()
    {
        yield return new WaitForSeconds(0.2f); // Or increase to 0.1f if it's too quick

        foreach (GameObject flash in muzzleFlashes)
        {
            if (flash != null)
                flash.SetActive(false);
        }
    }

    public void StartShooting()
    {
        isShooting = true;
    }

    public void StopShooting()
    {
        isShooting = false;

        foreach (GameObject flash in muzzleFlashes)
        {
            if (flash != null)
                flash.SetActive(false);
        }
    }
}
