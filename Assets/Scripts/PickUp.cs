using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Ammo pickup for one specific gun. Set "Ammo For" in the Inspector.
// The ammo goes to that gun's spare ammo even if you're holding a different gun.
public class PickUp : MonoBehaviour
{
    public WeaponType ammoFor;
    public int ammoAmount;
    public WeaponSwitcher myWeaponSwitcher;

    // Start is called before the first frame update
    void Start()
    {
        if (myWeaponSwitcher == null)
            myWeaponSwitcher = FindFirstObjectByType<WeaponSwitcher>();
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            Weapon weapon = myWeaponSwitcher != null ? myWeaponSwitcher.GetWeapon(ammoFor) : null;
            if (weapon == null)
            {
                // Player doesn't have this gun in any slot - leave the pickup where it is
                Debug.LogWarning($"Ammo pickup for {ammoFor} touched, but no weapon slot has that gun.", this);
                return;
            }
            weapon.AddAmmo(ammoAmount);
            Destroy(gameObject);
        }
    }

}
