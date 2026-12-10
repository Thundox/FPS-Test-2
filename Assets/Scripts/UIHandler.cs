using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIHandler : MonoBehaviour
{
    public Image deathImage;
    public float fadeDuration;
    public TextMeshProUGUI playerAmmo;
    public TextMeshProUGUI grenadeAmmo;
    public WeaponSwitcher myWeaponSwitcher;
    public PlayerMovement myPlayerMovement;
    public Shoot myShoot;
    public ThrowingTutorial myThrowable;
    public Image healthBarImage;
    public float barMaskWidth;
    public RectTransform barMaskRectTransform;
    public RawImage healthBarImageRaw;
    public float healthBarImageRawScrollSpeed;
    public Image DamageImage;
    public float DamageImageDuration;


    void Start()
    {
        // Fill in references left empty in the Inspector
        if (myShoot == null)
            myShoot = FindFirstObjectByType<Shoot>();
        if (myWeaponSwitcher == null)
            myWeaponSwitcher = FindFirstObjectByType<WeaponSwitcher>();
        if (myShoot == null)
            Debug.LogWarning("UIHandler: no Shoot component found, so ammo can't be shown.", this);
        UpdateWeaponUI();
        grenadeAmmo.text = "Grenades: " + myThrowable.totalThrows;
    }

    // Ammo / name / slot bar for whichever gun is equipped
    private void UpdateWeaponUI()
    {
        Weapon w = myShoot != null ? myShoot.currentWeapon : null;

        if (w == null)
        {
            playerAmmo.text = "No weapon"; // see Console: WeaponSwitcher / Weapon setup is missing
        }
        else
        {
            if (myShoot.isReloading == true)
            {
                playerAmmo.text = "Reloading...";
            }
            else
            {
                playerAmmo.text = w.ammoInGun + "-" + w.spareAmmo;
            }
        }

    }

    private void Awake()
    {
        barMaskWidth = barMaskRectTransform.sizeDelta.x;
        
    }

    void Update()
    {
        UpdateWeaponUI();
        grenadeAmmo.text = "Grenades: " + myThrowable.totalThrows;
        // [Placeholder]
        healthBarImage.fillAmount = (float)myPlayerMovement.health / myPlayerMovement.maxHealth;
        // Health bar
        Rect uvRect = healthBarImageRaw.uvRect;
        uvRect.x -= healthBarImageRawScrollSpeed * Time.deltaTime;
        healthBarImageRaw.uvRect = uvRect; 
        
        Vector2 barMaskSizeDelta = barMaskRectTransform.sizeDelta;
        barMaskSizeDelta.x = (float)myPlayerMovement.health / myPlayerMovement.maxHealth * barMaskWidth;
        barMaskRectTransform.sizeDelta = barMaskSizeDelta;

    }

    public void PlayerDamageEffect()
    {
        DamageImage.enabled = true;
        StartCoroutine(DamageEffectDisplay());
    }

    IEnumerator DamageEffectDisplay()
    {
        float timePassed = 0f;
        while (timePassed < DamageImageDuration)
        {
            
            timePassed += Time.deltaTime;
            yield return null; // Wait for next frame
        }
        DamageImage.enabled = false;
    }

    IEnumerator FadeImage()
    {
        float timePassed = 0f;
        Color currentColor = deathImage.color;
        Color targetColor = new Color(0f, 0f, 0f, 1f);

        while (timePassed < fadeDuration)
        {
            deathImage.color = Color.Lerp(currentColor, targetColor, timePassed / fadeDuration);
            timePassed += Time.deltaTime;
            yield return null; // Wait for next frame
        }
        deathImage.color = targetColor;
        SceneManager.LoadScene("SampleScene");
    }

    public void startFade()
    {
        StartCoroutine(FadeImage());
    }
}
