using UnityEngine;

public class AmmoPack : MonoBehaviour
{
    public float pickupRadius = 0.9f;
    public float expireTime = 15f;
    public static AmmoPack Instance;
    private void Awake()
    {
        Instance = this;
    }
    // if we walk over ammo pack add 10 ammo to whatever gun
    void OnTriggerEnter2D(Collider2D other)
    {
        var p = other.GetComponent<PlayerController>();
        if (p != null && p.tag == "Player")  
        {
            Weapon.Instance.totalAmmo += 10;
            Destroy(gameObject);
        }
        }
        void Start()

    {
        //after 15 seconds disappear if player hasnt collected it
        Destroy(gameObject, expireTime);
    }


}
