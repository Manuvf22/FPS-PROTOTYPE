using TMPro;
using UnityEngine;
using UnityEngine.Audio;

public class WeaponController : MonoBehaviour
{
    [Header("Weapon Stats")]
    public int damage = 25;
    public float fireRate = 0.5f;
    public int maxAmmo = 30;
    public int currentAmmo;
    public float reloadTime = 2f;
    public float range = 100f;

    [Header("References")]
    public Camera fpsCam;
    public ParticleSystem muzzleFlash;
    public GameObject impactEffect;
    public Transform firePoint;

    [Header("Bullet Trail Effect")]
    public LineRenderer bulletTrail;
    public float bulletTrailTime = 0.05f;

    [Header("UI")]
    public TMP_Text ammoText;

    [Header("Shooting Settings")]
    public LayerMask shootableLayers;
    public float bulletSpread = 0.1f;

    private float nextFireTime = 0f;
    private bool isReloading = false;

    public AudioSource audioSource;
    public AudioClip soundShoot;
    public AudioClip soundReload;
    void Start()
    {
        currentAmmo = maxAmmo;
        if (fpsCam == null)
            fpsCam = Camera.main;

        // Si no se especificó layer, disparar a todo menos al jugador
        if (shootableLayers == 0)
            shootableLayers = ~LayerMask.GetMask("Player");

        UpdateAmmoUI();

        if (ammoText == null)
        {
            Debug.LogError("AmmoText is NOT assigned in WeaponController!");
        }
        else
        {
            Debug.Log("AmmoText found and assigned correctly");
        }
    }

    void Update()
    {
        if (isReloading)
            return;

        if (Input.GetButton("Fire1") && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Shoot();
        }

        if (Input.GetKeyDown(KeyCode.R) && currentAmmo < maxAmmo)
        {
            StartCoroutine(Reload());
        }

        if (currentAmmo <= 0 && !isReloading)
        {
            StartCoroutine(Reload());
        }

        UpdateAmmoUI();
    }

    void Shoot()
    {
       
        
        
        if (currentAmmo <= 0)
            return;

        currentAmmo--;

        // Efecto de disparo (Muzzle Flash)
        if (muzzleFlash != null)
        {
            muzzleFlash.Play();
        }

        if (audioSource != null && soundShoot != null)
        {
            audioSource.PlayOneShot(soundShoot);
        }

        // Determinar origen del disparo
        Vector3 shootOrigin = fpsCam.transform.position;
        Vector3 shootDirection = fpsCam.transform.forward;

        // Agregar spread aleatorio (dispersión)
        shootDirection.x += Random.Range(-bulletSpread, bulletSpread);
        shootDirection.y += Random.Range(-bulletSpread, bulletSpread);
        shootDirection.z += Random.Range(-bulletSpread, bulletSpread);
        shootDirection.Normalize();

        RaycastHit hit;
        bool didHit = Physics.Raycast(shootOrigin, shootDirection, out hit, range, shootableLayers);

        Vector3 hitPoint;
        if (didHit)
        {
            hitPoint = hit.point;
            Debug.Log("HIT: " + hit.transform.name + " | Layer: " + LayerMask.LayerToName(hit.transform.gameObject.layer) + " | Distance: " + hit.distance);

            // Daño a enemigos
            EnemyHealth enemy = hit.transform.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                Debug.Log("✓ Damaged enemy for " + damage + " HP");
            }
            else
            {
                Debug.Log("Hit object has no EnemyHealth component");
            }

            // Efecto de impacto
            if (impactEffect != null)
            {
                GameObject impact = Instantiate(impactEffect, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(impact, 2f);
            }
        }
        else
        {
            hitPoint = shootOrigin + shootDirection * range;
            Debug.Log("Shot missed - no hit");
        }

        // Bullet Trail (estela de bala)
        if (bulletTrail != null && firePoint != null)
        {
            StartCoroutine(ShowBulletTrail(firePoint.position, hitPoint));
        }

        // Debug visual
        Debug.DrawRay(shootOrigin, shootDirection * range, didHit ? Color.red : Color.yellow, 1f);
    }

    System.Collections.IEnumerator ShowBulletTrail(Vector3 startPoint, Vector3 endPoint)
    {
        LineRenderer trail = Instantiate(bulletTrail);
        trail.SetPosition(0, startPoint);
        trail.SetPosition(1, endPoint);

        yield return new WaitForSeconds(bulletTrailTime);

        Destroy(trail.gameObject);
    }

    System.Collections.IEnumerator Reload()
    {
        isReloading = true;
        Debug.Log("Reloading...");
        if (audioSource != null && soundReload != null)
        {
            audioSource.PlayOneShot(soundReload);
        }
        yield return new WaitForSeconds(reloadTime);

        currentAmmo = maxAmmo;
        isReloading = false;
        Debug.Log("Reload complete!");
    }

    void UpdateAmmoUI()
    {
        if (ammoText != null)
        {
            if (isReloading)
            {
                ammoText.text = "RELOADING...";
            }
            else
            {
                ammoText.text = currentAmmo + " / " + maxAmmo;
            }
        }
    }
}