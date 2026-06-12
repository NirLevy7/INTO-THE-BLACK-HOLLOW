using UnityEngine;

public class WeaponShoot : MonoBehaviour
{
    public MeshRenderer muzzleFlashRenderer;
    public AudioSource audioSource;
    public AudioClip shootClip;
    public float muzzleFlashDuration = 0.05f;

    public int damage = 25; // Adjust as needed

    void Update()
    {
        if (Input.GetButtonDown("Fire1") && gameObject.activeInHierarchy)
        {
            if (audioSource != null && shootClip != null)
                audioSource.PlayOneShot(shootClip);

            if (muzzleFlashRenderer != null)
                StartCoroutine(ShowMuzzleFlash());

            ShootRaycast();
        }
    }

    System.Collections.IEnumerator ShowMuzzleFlash()
    {
        muzzleFlashRenderer.enabled = true;
        yield return new WaitForSeconds(muzzleFlashDuration);
        muzzleFlashRenderer.enabled = false;
    }

    void ShootRaycast()
    {
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 100f))
        {
            EnemyChase enemy = hit.collider.GetComponentInParent<EnemyChase>();
            if (enemy != null)
            {
                // Pass hit point and normal for accurate blood
                enemy.TakeDamage(damage, hit.point, hit.normal);
            }
        }
    }
}
