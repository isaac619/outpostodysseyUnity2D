using System.Collections;
using UnityEngine;

public class BearTrap : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public Sprite bearTrapOpen;
    public Sprite bearTrapClosed;
    AudioSource audioSource;
    public AudioClip trapSound;
    public AudioClip placed;
    void Start()
    {
        
        GameObject bearTrapAudioSource = new GameObject("bearTrapAudioSource");
        bearTrapAudioSource.AddComponent<AudioSource>();
        bearTrapAudioSource.transform.SetParent(transform);
        audioSource = bearTrapAudioSource.GetComponent<AudioSource>();
        spriteRenderer.sprite = bearTrapOpen;
        // when placed play sound 
        audioSource.PlayOneShot(placed, 2f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        
        // when a zombie enters trap, switch to closed sprite, play sound then kill them 
        EnemyZombie zombie= other.GetComponent<EnemyZombie>();
        // if not zombie dont activate
        if (zombie != null && zombie.tag == "Enemy")  
        {
        if (audioSource != null && trapSound!= null) audioSource.PlayOneShot(trapSound);
            StartCoroutine(bearTrapKill(zombie));
        }
        }
    public IEnumerator bearTrapKill(EnemyZombie zombie)
    {
        spriteRenderer.sprite = bearTrapClosed;
        zombie.speed = 0f;
        //play audio here
        yield return new WaitForSeconds(0.3f);
        zombie.health.Die();
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }
}
