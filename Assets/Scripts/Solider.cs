using UnityEngine;

public class Solider : MonoBehaviour
{
    Health health;
    public float range = 6f;
    public float fireRate = 0.5f;
    public int damage = 15;
    public GameObject bulletPrefab;
    public Sprite bulletSprite;
    public Transform firePoint;
    private float fireCooldown;
    private EnemyZombie target;
    public float speed = 7f;
    AudioSource audioSource;
    AudioClip fireSound;


    // have the soldier follow the player, uses same logic as zombie 
    void followPlayer()
    {
        // threshold to stop approaching the player
        float randDist = Random.Range(0.4f, 0.8f)*10;
        if (RoundManager.Instance.player != null&& Vector2.Distance(RoundManager.Instance.player.transform.position , transform.position) >randDist)
        {
            // turn toward player
            Vector2 dir = (RoundManager.Instance.player.transform.position - transform.position).normalized;
            // approach 
            GetComponent<Rigidbody2D>().velocity = dir * speed;
        }else
        {
            // stop moving
            GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        }
    }


    void Start()
    {
        fireSound = WeaponManagement.Instance.RifleFireSound;
        if (firePoint == null)
        {
            // Create a default fire point if missing
            GameObject firepointDefault = new GameObject("FirePoint");
            firepointDefault.transform.SetParent(transform);
            Vector3 firepointPos= new Vector3(2.7f, -.25f, 0f);
            firepointDefault.transform.localPosition = firepointPos;
            firePoint = firepointDefault.transform;

            // set audio
            GameObject soliderAudioSource = new GameObject("SoliderAudioSource");
            soliderAudioSource.AddComponent<AudioSource>();
            soliderAudioSource.transform.SetParent(transform);
            audioSource = soliderAudioSource.GetComponent<AudioSource>();
        }
    }



    void Update()
    {
        followPlayer();
        fireCooldown -= Time.deltaTime;

        if (target == null || Vector2.Distance(transform.position, target.transform.position) > range)
            AcquireTarget();
        // fire if we have a target 
        if (target != null && fireCooldown <= 0f)
        {
            FireAt(target);
            fireCooldown = fireRate;
            Vector2 direction = target.transform.position - transform.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
    }

    // below uses turret logic, so he is basically a walking turret/zombie
    void AcquireTarget()
    {
        // find all objects in range
        Collider2D[] objects= Physics2D.OverlapCircleAll(transform.position, range);
        float closest = Mathf.Infinity;
        EnemyZombie best = null;

        // out of all the zombies find which is closest and assign as best
        foreach (var obj in objects)
        { 
            EnemyZombie zombie = obj.GetComponent<EnemyZombie>();
            if (zombie != null)
            {
                float d = Vector2.Distance(transform.position, zombie.transform.position);
                if (d < closest)
                {
                    closest = d;
                    best = zombie;
                }
            }
        }

        target = best;
    }

    void FireAt(EnemyZombie enemy)
    {
        if (enemy == null) return;

        // aim towards target
        Vector2 dir = (enemy.transform.position - firePoint.position).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        firePoint.rotation = Quaternion.Euler(0, 0, angle);

        // send bullets toward target and play firing sound
        if (audioSource != null && fireSound != null) audioSource.PlayOneShot(fireSound);
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Rigidbody2D rigidbody = bullet.GetComponent<Rigidbody2D>();
        rigidbody.velocity = firePoint.right * 10f;

        Projectile proj = bullet.GetComponent<Projectile>();
        if (proj != null) proj.damage = damage;
    }

}
