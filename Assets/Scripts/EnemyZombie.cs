using UnityEngine;
using System.Collections.Generic;
using System.Text;

public class EnemyZombie : MonoBehaviour
{   
    public static EnemyZombie Instance;
    public float speed = 1.6f;
    public float attackRange = 0.1f;
    public int damage = 10;
    public float attackCooldown = 1.0f;
    public float detectionRadius = 15f;

    public float playerPriority = 0.6f;
    public float turretPriority = 1.0f;

    float attackTimer = 0f;
    float recalcTimer = 0f;
    public float recalcInterval = 0.25f;

    Transform currentTarget;
    Rigidbody2D rigidBody;
    public Health health;
    public AudioClip zombieRegular;
    public AudioClip zombieAttack;
    public AudioClip zombieDeath;
    AudioSource audioSource;
    void Awake()
    {
        // set some defaults 
        Instance = this;
        int round = RoundManager.Instance.roundNumber;
        rigidBody = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        health.currentHP = round * 2 + 28;
        speed = speed + round * 0.1f;
        gameObject.tag = "Enemy";
        health.onDeath += OnDeath;
        GameObject zombieAudioSource = new GameObject("zombieAudioSource");
        zombieAudioSource.AddComponent<AudioSource>();
        audioSource = zombieAudioSource.GetComponent<AudioSource>();
        zombieAudioSource.GetComponent<AudioSource>().spatialBlend = 1.0f; 
        zombieAudioSource.GetComponent<AudioSource>().maxDistance = 50f;
    }

    void Update()
    {
        // at lower zombie counts there is more frequent zombie sounds
        // so we can locate them easier
        // at higher counts the sounds are less frequent to preserve my hearing 
        float rand = Random.Range(0f,1f);
        if(SpawnManager.Instance.activeEnemies<=2)
        {
            if(rand < 0.005f && !audioSource.isPlaying)
            {
                audioSource.PlayOneShot(zombieRegular, 1.7f);
            }
        }
        else if(SpawnManager.Instance.activeEnemies<=10)
        {
            if(rand< 0.0009f && !audioSource.isPlaying)
            {
                audioSource.PlayOneShot(zombieRegular, 1.7f);
            }
        }
        else
        {
            if(rand< 0.00001f && !audioSource.isPlaying)
            {
                audioSource.PlayOneShot(zombieRegular, 1.7f);
            }
        }
        // used later to store their position so when their game object gets destroyed the sound can continue playing 
        audioSource.transform.position = transform.position;
        //subtract timers by time elapsed
        attackTimer -= Time.deltaTime;
        recalcTimer -= Time.deltaTime;
    
        //if our recalc timer expires then recalculate for a new target
        if (recalcTimer <= 0f) { 
            //reset timer
            recalcTimer = recalcInterval; 
            RecalculateTarget(); 
        }

        // if we have a target
        if (currentTarget != null)
        {
            // approach target
            // by facing their direction and increasing velocity
            Vector2 dir = (currentTarget.position - transform.position).normalized;
            rigidBody.velocity = dir * speed;
            // stops jittering with constant rotation shifting
            if (dir.magnitude > 0.1f)
            {
                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0, 0, angle);
            }
            // if within hitting range then attack
            float dist = Vector2.Distance(transform.position, currentTarget.position);
            if (dist <= attackRange && attackTimer <= 0f)
            {
                Attack(currentTarget);
                attackTimer = attackCooldown;
            }
        }
        else
        {
            // if no targets stop moving
            rigidBody.velocity = Vector2.zero;
        }
        
    }

    void RecalculateTarget()
    {
        //candidates to attack
        List<(Transform person, float prio)> candidates = new List<(Transform, float)>();
        var player = FindObjectOfType<PlayerController>();
        // add player to candidatesj
        if (player != null) candidates.Add((player.transform, playerPriority));

        // find all the objects to filter out the other solider or soliders
        Collider2D[] objectsInRadius= Physics2D.OverlapCircleAll(transform.position, detectionRadius);
        foreach (var obj in objectsInRadius)
        {
            if (obj.CompareTag("Solider")) candidates.Add((obj.transform, 0.9F));
        }

        Transform best = null;
        float bestScore = Mathf.Infinity;
        // go through candidates and find best based on weighted score measured by distance and priority weight
        // lower score is better so a lower weight is better
        foreach (var item in candidates)
        {
            if (item.person == null) continue;
            float dist = Vector2.Distance(transform.position, item.person.position);
            float score = dist * item.prio;
            if (score < bestScore)
            {
                bestScore = score;
                best = item.person;
            }
        }
        //avoid rapid switching back and forth  only switch if new is significantly better
        if (best != null && currentTarget != null && best != currentTarget)
        {
            float currentScore = Vector2.Distance(transform.position, currentTarget.position) * 1f; // assume default multiplier 1
            if (bestScore > currentScore * 0.95f)
            {
                // do not switch, not a big enough improvement
                return;
            }
        }
        currentTarget = best;
    }

    // attack the player or solider
    void Attack(Transform target)
    {
        // lower targets hp
        var health = target.GetComponent<Health>();
        if (health != null) health.TakeDamage(damage);
        audioSource.PlayOneShot(zombieAttack,3f);
        // play attack sound
    }

    void OnDeath()
    {
        // play sound on death
        if (audioSource != null && zombieDeath != null)
        {
        audioSource.PlayOneShot(zombieDeath,2.5f);
        }
        // notify RoundManager
        RoundManager.Instance?.OnEnemyKilled(10, transform.position);
        // delete zombie prefab
        Destroy(audioSource.gameObject,zombieDeath.length+3f);
    }

}
