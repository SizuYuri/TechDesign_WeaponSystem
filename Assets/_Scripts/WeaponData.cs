using UnityEngine;

[CreateAssetMenu(fileName = "WeaponData", menuName = "WeaponSystem/WeaponData")]
public class WeaponData : ScriptableObject
{
    [Header("Basic")]
    public string weaponName = "New Weapon";
    public float damage = 10f;
    public float fireRate = 0.2f;          // интервал между выстрелами
    public int magazineSize = 30;
    public int totalReserveAmmo = 90;
    public float reloadTime = 2f;

    [Header("Accuracy")]
    public float spread = 0.5f;
    public float recoilForce = 2f;

    [Header("Shotgun Settings")]
    public int pelletCount = 1;            // 1 для пистолета/винтовки, >1 для дробовика
    public float range = 100f;

    [Header("Audio")]
    public AudioClip shootSound;
    public AudioClip reloadSound;

    [Header("Visual")]
    public GameObject muzzleFlashPrefab;
    public GameObject projectilePrefab;    // опционально
}