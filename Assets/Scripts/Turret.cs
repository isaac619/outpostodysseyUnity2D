using UnityEngine;

public class Turret : MonoBehaviour
{
    public float range = 6f;
    public float fireRate = 0.5f;
    public int damage = 15;
    public GameObject bulletPrefab;
    public Transform firePoint;
    public Sprite bulletSprite;
    private float fireCooldown;
    private EnemyZombie target;
    AudioSource audioSource;
    AudioClip fireSound;
    AudioClip BuildSound;

    void Start()
    {
        // set sounds
        fireSound = WeaponManagement.Instance.RifleFireSound;
        BuildSound = BuildingPlacement.Instance.TurretBuildSound;
        if (firePoint == null)
        {

            // set fire point
            bulletPrefab.GetComponent<SpriteRenderer>().sprite = bulletSprite;
            // Create a default fire point if missing
            GameObject firepointDefault = new GameObject("FirePoint");
            firepointDefault.transform.SetParent(transform);
            firepointDefault.transform.localPosition = Vector3.right * 0.5f;
            firePoint = firepointDefault.transform;
            // set audio point
            GameObject turretAudioSource = new GameObject("TurretAudioSource");
            turretAudioSource.AddComponent<AudioSource>();
            turretAudioSource.transform.SetParent(transform);
            audioSource = turretAudioSource.GetComponent<AudioSource>();
            turretAudioSource.GetComponent<AudioSource>().spatialBlend = 1.0f; 
            turretAudioSource.GetComponent<AudioSource>().maxDistance = 50f;

        }
        // play build sound when placed
        audioSource.PlayOneShot(BuildSound,2f);
    }

    void Update()
    {
        if(bulletPrefab.GetComponent<SpriteRenderer>().sprite != bulletSprite)
        {
            bulletPrefab.GetComponent<SpriteRenderer>().sprite = bulletSprite;
        }
        fireCooldown -= Time.deltaTime;
        
        // get target to shoot at 
        if (target == null || Vector2.Distance(transform.position, target.transform.position) > range)
            AcquireTarget();
        // fire at target by facing it 
        if (target != null && fireCooldown <= 0f)
        {
            FireAt(target);
            fireCooldown = fireRate;
            Vector2 direction = target.transform.position - transform.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
    }

    void AcquireTarget()
    {
        // get all nearby objects
        Collider2D[] objects= Physics2D.OverlapCircleAll(transform.position, range);
        float closest = Mathf.Infinity;
        EnemyZombie best = null;

        // go through list of nearby objects if it is a zombie find clostest to shoot first
        foreach (var obj in objects)
        {
            EnemyZombie zombie = obj.GetComponent<EnemyZombie>();
            if (zombie != null)
            {
                float dist = Vector2.Distance(transform.position, zombie.transform.position);
                if (dist < closest)
                {
                    closest = dist;
                    best = zombie;
                }
            }
        }

        target = best;
    }

    // fire at chosen nearby zombie
    void FireAt(EnemyZombie enemy)
    {
        if (enemy == null) return;

        Vector2 dir = (enemy.transform.position - firePoint.position).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        firePoint.rotation = Quaternion.Euler(0, 0, angle);
        if (audioSource != null && fireSound != null) audioSource.PlayOneShot(fireSound);
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Rigidbody2D rigidbody = bullet.GetComponent<Rigidbody2D>();
        rigidbody.velocity = firePoint.right * 10f;

        Projectile proj = bullet.GetComponent<Projectile>();
        if (proj != null) proj.damage = damage;
    }

}

