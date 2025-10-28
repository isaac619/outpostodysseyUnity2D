using System;
using System.Xml.Schema;
using Unity.PlasticSCM.Editor.WebApi;
using UnityEngine;
using System.Collections;

public class Weapon : MonoBehaviour
{
    public static Weapon Instance;
    public GameObject projectilePrefab;
    public float fireRate = 3f; // shots per second
    public int damage = 10;
    public AudioClip fireSound;
    public AudioClip reloadSound;
    float cooldown = 0f;
    public AudioSource audioSource;
    public bool shotgunFireType = false;
    public int shotgunPellets = 5;
    public float shotgunSpeed= 15f;
    public float spreadAngle = 30f;
    public int ammoLoaded;
    public int totalAmmo;
    // 0 = pistol, 1 = shotgun, 2 = rifle
    public int WeaponType = 0;
    public bool isReloading = false;

    void Awake()
    {
        audioSource = PlayerController.Instance.audioSource;
        Instance = this;
        ammoLoaded = 10;
        totalAmmo = 40;
    }

    void Update()
    {
        
        cooldown = Mathf.Max(0, cooldown - Time.deltaTime);
        // listen for reload
        if(Input.GetKeyDown(KeyCode.R))
        {
            Reload();
        }
    }

    public void TryFire(Transform firePoint)
    {
        // cant fire if unloaded or in a cooldown or if currently reloading
        if (cooldown > 0f || ammoLoaded<= 0 || isReloading) return;
        // if its not shotgun fire regular
        if (!shotgunFireType)
        {
            Fire(firePoint,false);
            ammoLoaded--;
            Debug.Log("Ammo: " + ammoLoaded);
        }
        else
        {
            // if it is a shotgun it shoots in several pellets in a cone shape
        if (audioSource != null && fireSound != null) audioSource.PlayOneShot(fireSound);
           float angleStep = spreadAngle / (shotgunPellets-1);
           float startingAngle = -spreadAngle / 2;
            // shoot each pellet in an angle
            for (int i = 0; i < shotgunPellets; i++)
            {
                cooldown = 1f / fireRate;
                float angleOffset = startingAngle + (angleStep * i);
                Quaternion pelletRotation = firePoint.rotation * Quaternion.Euler(0, 0, angleOffset);

                var go = Instantiate(projectilePrefab, firePoint.position, pelletRotation);
                var proj = go.GetComponent<Projectile>();
                if (proj != null) { 
                    proj.SetDamage(damage);       
                }

            }
            ammoLoaded--;
        }   
    }

    void Fire(Transform firePoint,bool shotgun)
    {
        cooldown = 1f / fireRate;
        var go = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
        var proj = go.GetComponent<Projectile>();
        if (proj != null) proj.SetDamage(damage);
        if (audioSource != null && fireSound != null) audioSource.PlayOneShot(fireSound);
    }
    // reload 
    void Reload()
    {
        // pistol
        if (totalAmmo <= 0) return;
        audioSource.PlayOneShot(reloadSound);
        StartCoroutine(ReloadCoroutine());
    }

    // first find the amount of time we reload for based on gun then we refresh the bullet count and update the total ammo count 
    // note bullets in gun are saved and passed to next magazine
    public IEnumerator ReloadCoroutine()
    {
        isReloading = true;
        UIManager.Instance.Reloading = true;
        switch (Weapon.Instance.WeaponType)
        {
            // pistol
            case 0:
                yield return new WaitForSeconds(1.25f);
                break;
            // shotgun
            case 1:
                yield return new WaitForSeconds(3.5f);
                break;
            // rifle
            case 2:
                yield return new WaitForSeconds(3.5f);
                break;
            // minigun
            case 3:
                yield return new WaitForSeconds(8f);
                break;
            // raygun
            case 4:
                yield return new WaitForSeconds(3.5f);
                break;
            default:
                yield return new WaitForSeconds(2f);
                break;

        }
        if (WeaponType == 0 && ammoLoaded != 10)
        {
            totalAmmo -= 10 - ammoLoaded;
            ammoLoaded = 10;
        }
        // shotgun
        if (WeaponType == 1 && ammoLoaded != 5)
        {
            totalAmmo -= 5- ammoLoaded;
            ammoLoaded = 5;

        }
        // rifle
        if (WeaponType == 2 && ammoLoaded!=30)
        {
            totalAmmo -= 30 - ammoLoaded;
            ammoLoaded = 30;
        }
        // minigun 
        if (WeaponType == 3 && ammoLoaded!=250)
        {
            totalAmmo -= 250- ammoLoaded;
            ammoLoaded = 250;
        }
        // raygun
        if (WeaponType == 4 && ammoLoaded!=25)
        {
            totalAmmo -= 25- ammoLoaded;
            ammoLoaded = 25;
        }
        UIManager.Instance.Reloading = false;
        isReloading = false;
    }
}
