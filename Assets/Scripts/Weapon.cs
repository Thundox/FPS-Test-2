using UnityEngine;

// Identifies a gun. Ammo pickups use this to know which gun they refill
// (a pickup prefab can't reference a gun object in the scene, but it can store this).
// Add a new entry here when you add a new gun.
public enum WeaponType
{
    Handgun,
    CrescentPlasma,
}

// Put this on each gun's root GameObject (e.g. "Handgun", "Crescent Plasma" under the camera).
// It holds everything that is specific to that gun, including its own ammo,
// so each gun keeps its ammo count when you swap away and back.
public class Weapon : MonoBehaviour
{
    [Header("Identity")]
    public WeaponType weaponType;
    public string displayName = "Weapon";

    [Header("Ammo")]
    public int ammoInGun = 10;
    public int magazineCapacity = 10;
    public int spareAmmo = 10;

    [Header("Firing")]
    public int damage = 10;
    public float shootDelay = 0.2f;
    public float reloadTime = 2f;
    [Tooltip("Hold-to-charge knockback (raycast guns only)")]
    public bool chargingWeapon;

    [Header("Projectile gun (leave Is Projectile Gun off for raycast guns)")]
    public bool isProjectileGun;
    public GameObject projectile;
    [Tooltip("Projectiles spawn here. Also spun while idle if Rotating Barrel Speed > 0.")]
    public Transform rotatingBarrel;
    public int rotatingBarrelSpeed;

    [Header("Effects (all optional)")]
    public Animator animator;          // needs "Shoot" and "Reload" triggers to animate them
    public AudioSource shotSound;
    public ParticleSystem muzzleParticleSystem;
    public Light muzzleLight;

    public bool CanReload => spareAmmo > 0 && ammoInGun < magazineCapacity;

    public void AddAmmo(int amount)
    {
        spareAmmo += amount;
    }
}
