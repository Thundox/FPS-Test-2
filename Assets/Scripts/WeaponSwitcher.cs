using UnityEngine;

// Put this on PlayerCamera (next to Shoot).
// Drag each gun's Weapon into a slot: Slot 0 = key 1, Slot 1 = key 2 ... Slot 8 = key 9.
// Empty slots are ignored, so keys 3-9 are ready for future guns.
public class WeaponSwitcher : MonoBehaviour
{
    public Shoot shoot;
    public Weapon[] slots = new Weapon[9];
    [Tooltip("Slot equipped at start (0 = key 1)")]
    public int startingSlot = 0;

    public int CurrentSlot { get; private set; } = -1;

    void Awake()
    {
        if (shoot == null)
            shoot = GetComponent<Shoot>();
        SwitchTo(0);
    }

    void Update()
    {
        // PauseMenu disables Shoot while paused - don't swap guns then either
        if (shoot == null || !shoot.enabled)
            return;

        for (int i = 0; i < slots.Length && i < 9; i++)
        {
            //  ALPHA 1 IS 1 ABOVE Q (NOT KEYPAD)
            if (Input.GetKeyDown(KeyCode.Alpha1 + i) || Input.GetKeyDown(KeyCode.Keypad1 + i))
            {
                SwitchTo(i);
                break;
            }
        }
    }

    public void SwitchTo(int slot, bool force = false)
    {
        if (slot < 0 || slot >= slots.Length || slots[slot] == null)
            return; // empty slot - do nothing
        if (slot == CurrentSlot && !force)
            return; // already holding it

        // Show only the selected gun's model
        foreach (Weapon w in slots)
        {
            if (w != null)
                w.gameObject.SetActive(false);
        }
        slots[slot].gameObject.SetActive(true);

        CurrentSlot = slot;
        shoot.Equip(slots[slot]);
    }

    // Used by ammo pickups to find the gun they belong to (even if it isn't held)
    public Weapon GetWeapon(WeaponType type)
    {
        foreach (Weapon w in slots)
        {
            if (w != null && w.weaponType == type)
                return w;
        }
        return null;
    }

}
