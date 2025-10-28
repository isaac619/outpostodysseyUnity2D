using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    public float speed = 12f;
    public float lifeSeconds = 1.4f;
    public int damage = 10;
    public SpriteRenderer projectileSprite;
    public Sprite pistolBulletSprite;
    public Sprite shotgunBulletSprite;
    public Sprite RifleBulletSprite;
    public Sprite raySprite;
    private Rigidbody2D rigidBody;

    void Awake() { rigidBody = GetComponent<Rigidbody2D>(); }

    public void SetDamage(int dam) { damage = dam; }

    void Start()
    {
        CircleCollider2D collider = GetComponent<CircleCollider2D>();
        collider.radius = 0.15f;
        if (Weapon.Instance != null)
        {
            // swap projectile sprite based on weapon
            switch (Weapon.Instance.WeaponType)
            {
                case 0:
                    projectileSprite.sprite = pistolBulletSprite;
                    break;
                case 1:
                    projectileSprite.sprite = shotgunBulletSprite;
                    break;
                case 2:
                    projectileSprite.sprite = RifleBulletSprite;
                    break;
                case 3:
                    projectileSprite.sprite = RifleBulletSprite;
                    break;
                case 4:
                    projectileSprite.sprite = raySprite;
                    collider.radius = 1f;
                    break;
                default:
                    break;
            }
        }
        // send bullet flying at velocity speed toward where the sprite is facing
        rigidBody.velocity = transform.right * speed;
        Destroy(gameObject, lifeSeconds);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        var h = other.GetComponent<Health>();
        //bullets dont damage player or solider
        if (h != null && other.name != "Player" && other.name!="SoliderPrefab(Clone)")
        {   
            h.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
