using UnityEngine;

public class HealthPack : MonoBehaviour
{
    public int healAmount = 25;
    public float pickupRadius = 0.6f;
    public float expireTime = 15f;
    public static HealthPack Instance;

    private void Awake()
    {
        Instance = this;
    }
    // if we walk over health pack heal by 25 and dont use if health is 100
    void OnTriggerEnter2D(Collider2D other)
    {
        var p = other.GetComponent<PlayerController>();
        if (p != null && p.health != null && p.health.currentHP != 100)
        {
            p.health.Heal(healAmount);
            Destroy(gameObject);
        }
    }


    void Start()
    {
        // delete after 15 seconds if player has not picked it up
        Destroy(gameObject, expireTime);
    }
}
