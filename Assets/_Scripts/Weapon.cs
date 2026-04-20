using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Weapon : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private WeaponData data;

    [Header("References")]
    [SerializeField] private Text ammoText;
    [SerializeField] private Transform firePoint;
    [SerializeField] private Camera playerCamera;

    private int currentAmmo;
    private int currentReserve;
    private float nextFireTime;
    private bool isReloading;

    public bool IsReloading => isReloading;
    public WeaponData Data => data;

    private void Start()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;

        currentAmmo = data.magazineSize;
        currentReserve = data.totalReserveAmmo;

        UpdateUI();
    }

    private void OnEnable()
    {
        UpdateUI();
    }

    private void Update()
    {
        if (isReloading)
            return;

        if (Input.GetButton("Fire1") && Time.time >= nextFireTime && currentAmmo > 0)
        {
            Shoot();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            if (CanReload())
            {
                StartCoroutine(Reload());
            }
        }
    }

    private void Shoot()
    {
        if (currentAmmo <= 0)
            return;

        currentAmmo--;
        nextFireTime = Time.time + data.fireRate;
        UpdateUI();

        if (data.shootSound != null)
            AudioSource.PlayClipAtPoint(data.shootSound, transform.position);

        if (data.muzzleFlashPrefab != null && firePoint != null)
            Instantiate(data.muzzleFlashPrefab, firePoint.position, firePoint.rotation);

        int pellets = Mathf.Max(1, data.pelletCount);

        for (int i = 0; i < pellets; i++)
        {
            Vector3 direction = playerCamera.transform.forward;
            direction += Random.insideUnitSphere * data.spread;
            direction.Normalize();

            if (Physics.Raycast(playerCamera.transform.position, direction, out RaycastHit hit, data.range))
            {
                EnemyTarget enemy = hit.collider.GetComponent<EnemyTarget>();
                if (enemy != null)
                {
                    enemy.TakeDamage(data.damage);
                }
            }
        }

        playerCamera.transform.Rotate(-data.recoilForce, Random.Range(-1f, 1f), 0f);
    }

    private bool CanReload()
    {
        return !isReloading && currentAmmo < data.magazineSize && currentReserve > 0;
    }

    private IEnumerator Reload()
    {
        isReloading = true;

        Debug.Log($"{data.weaponName}: Reload started");

        if (data.reloadSound != null)
            AudioSource.PlayClipAtPoint(data.reloadSound, transform.position);

        yield return new WaitForSeconds(data.reloadTime);

        int neededAmmo = data.magazineSize - currentAmmo;
        int ammoToLoad = Mathf.Min(neededAmmo, currentReserve);

        currentAmmo += ammoToLoad;
        currentReserve -= ammoToLoad;

        isReloading = false;

        Debug.Log($"{data.weaponName}: Reload finished. Ammo {currentAmmo}/{currentReserve}");

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (ammoText != null)
        {
            ammoText.text = currentAmmo + " / " + currentReserve;
        }
    }
}