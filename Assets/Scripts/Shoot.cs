using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

// Fires whichever Weapon is currently equipped (set by WeaponSwitcher via Equip).
// Per-gun data (ammo, damage, effects...) lives on the Weapon component of each gun.
public class Shoot : MonoBehaviour
{
    [SerializeField]
    private float _maximumForce;

    [SerializeField]
    private float MaxChargeTime;

    private float _timeMouseButtonDown;

    private Camera _camera;

    [Header("Equipped weapon (set by WeaponSwitcher)")]
    public Weapon currentWeapon;

    public bool isReloading;
    public bool isShooting;
    public LayerMask shootableLayers;

    // Start is called before the first frame update
    void Awake()
    {
        _camera = GetComponent<Camera>();

    }

    void Start()
    {
        // Setup check: without a WeaponSwitcher nothing ever gets equipped, so the gun won't fire
        // and the ammo UI shows "No weapon".
        if (currentWeapon == null && FindFirstObjectByType<WeaponSwitcher>() == null)
        {
            Debug.LogWarning("Shoot: no weapon equipped and no WeaponSwitcher in the scene. Add WeaponSwitcher to PlayerCamera and a Weapon component to each gun.", this);
        }
    }

    // Swap to another gun. Cancels any pending reload / fire delay so they
    // don't finish on the new gun.
    public void Equip(Weapon weapon)
    {
        CancelInvoke(nameof(ReloadGun));
        CancelInvoke(nameof(SetIsShootingToFalse));
        isReloading = false;
        isShooting = false;
        if (currentWeapon != null && currentWeapon.muzzleLight != null)
            currentWeapon.muzzleLight.enabled = false;
        currentWeapon = weapon;
    }

    // Update is called once per frame
    void Update()
    {
        Weapon w = currentWeapon;
        if (w == null)
            return;

        if (Input.GetKeyDown(KeyCode.R) && isReloading == false && w.CanReload)
        {
            isReloading = true;
            if (w.animator != null) w.animator.SetTrigger("Reload");
            Invoke(nameof(ReloadGun), w.reloadTime);
        }

        if (isReloading == false && w.rotatingBarrel != null && w.rotatingBarrelSpeed != 0)
        {
            w.rotatingBarrel.Rotate(0, 0, -w.rotatingBarrelSpeed * Time.deltaTime);
        }

        // If reloading can't shoot
        if (isReloading == true || isShooting == true)
        {
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            _timeMouseButtonDown = Time.time;
        }

        if (Input.GetMouseButtonUp(0) && w.ammoInGun > 0 && w.isProjectileGun)
        {
            if (w.rotatingBarrel != null && w.projectile != null)
            {
                // spawn projectile and match rotation to barrel
                Instantiate(w.projectile, w.rotatingBarrel.position, w.rotatingBarrel.rotation);
                w.ammoInGun = w.ammoInGun - 1;
                isShooting = true;
                Invoke(nameof(SetIsShootingToFalse), w.shootDelay);
            }
        }

        // Raycast Shoot function
        if (Input.GetMouseButtonUp(0) && w.ammoInGun > 0 && !w.isProjectileGun)
        {
            isShooting = true;
            if (w.animator != null) w.animator.SetTrigger("Shoot");
            Invoke(nameof(SetIsShootingToFalse), w.shootDelay);
            w.ammoInGun = w.ammoInGun - 1;
            if (w.shotSound != null) w.shotSound.Play();
            if (w.muzzleParticleSystem != null) w.muzzleParticleSystem.Play();
            if (w.muzzleLight != null)
            {
                w.muzzleLight.enabled = true;
                StartCoroutine(DisableLightAfterDelay(w.muzzleLight, 0.1f));
            }
            Ray ray = new Ray(_camera.transform.position, _camera.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hitInfo, 9999f, shootableLayers, QueryTriggerInteraction.Ignore))
            {
                Zombie zombie = hitInfo.collider.transform.root.GetComponent<Zombie>();


                if (zombie != null)
                {
                    float mouseButtonDownDuration = Time.time - _timeMouseButtonDown;
                    float forcePercentage;
                    float forceMagnitude;  //Mathf.Lerp(1, _maximumForce, forcePercentage);

                    if (w.chargingWeapon == false)
                    {
                        forcePercentage = 1;
                    }

                    else if (mouseButtonDownDuration > MaxChargeTime)
                    {
                        forcePercentage = 1;
                    }
                    else
                    {
                        forcePercentage = mouseButtonDownDuration / MaxChargeTime;
                    }

                    forceMagnitude = forcePercentage * _maximumForce;


                    /*Vector3 forceDirection = zombie.transform.position - _camera.transform.position;
                    //forceDirection.y = 1;
                    forceDirection.Normalize();
                    */
                    Vector3 force = Vector3.forward;

                    zombie.TriggerRagdoll(force, hitInfo.point);
                    ScoreTracker myScoreTracker = FindObjectOfType<ScoreTracker>();
                    if (zombie.zombieHealth > w.damage)
                    {
                        myScoreTracker.damageScore += w.damage;
                    }
                    else if (zombie.zombieHealth > 0)
                    {
                        myScoreTracker.damageScore += zombie.zombieHealth;
                        myScoreTracker.killScore += 1;

                    }

                    zombie.zombieHealth = zombie.zombieHealth - w.damage;
                    Debug.Log("Zombie hit by weapon");
                    hitInfo.transform.GetComponent<Rigidbody>().AddForce(transform.forward * forceMagnitude, ForceMode.Impulse);
                }


            }

        }

    }

    public IEnumerator DisableLightAfterDelay(Light light, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (light != null) light.enabled = false;
    }
    public void SetIsShootingToFalse()
    {
        isShooting = false;
    }

    public void ReloadGun()
    {
        Weapon w = currentWeapon;
        isReloading = false;
        if (w == null || w.ammoInGun == w.magazineCapacity) // If ammo full return
        {
            return;
        }
        int ammoToRemove = w.magazineCapacity - w.ammoInGun;
        if (ammoToRemove <= w.spareAmmo)
        {
            w.spareAmmo = w.spareAmmo - ammoToRemove;
            w.ammoInGun = w.magazineCapacity;
        }
        else
        {
            w.ammoInGun = w.ammoInGun + w.spareAmmo;
            w.spareAmmo = 0;
        }
    }
}
