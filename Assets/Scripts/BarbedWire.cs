using UnityEngine;

public class BarbedWire : MonoBehaviour
{
    int enemiesEntered = 0;
    AudioSource audioSource;
    public AudioClip walkingThrough;
    public AudioClip placed;
    // Start is called before the first frame update
    void Start()
    {
        
        GameObject barbedWireAudioSource = new GameObject("barbedWireAudioSource");
        barbedWireAudioSource.AddComponent<AudioSource>();
        barbedWireAudioSource.transform.SetParent(transform);
        audioSource = barbedWireAudioSource.GetComponent<AudioSource>();
        // play sound when placed
        audioSource.PlayOneShot(placed, 2f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // if not zombie dont activate
        if(other.gameObject.tag != "Enemy") return;
        EnemyZombie zombie= other.GetComponent<EnemyZombie>();
        if(zombie != null)
        {
            // play sound when walking through and slow enemies down, also track how many enemies have walked through
        if (audioSource != null && walkingThrough!= null) audioSource.PlayOneShot(walkingThrough);
            enemiesEntered++;
            zombie.speed *= 0.25f;
            
        }
    }
    // when they leave the barbed wire reset their speed and after 10 people have entered then destroy the barbed wire
    void OnTriggerExit2D(Collider2D other)
    {
         
        if(other.gameObject.tag != "Enemy") return;
        EnemyZombie zombie= other.GetComponent<EnemyZombie>();
        if(zombie != null)
        {
            if(enemiesEntered >= 10)
            {
               Destroy(gameObject);
            }
            zombie.speed *= 4f;  
        }
    }
}
