using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    public int maxHP = 100;
    public int currentHP;

    public event Action onDeath;
    public event Action<int> onDamage;
    private bool isDead = false;

    public GameObject gravestone;
    void Awake()
    {
        currentHP = maxHP;
    }
    void Update()
    {
        if(currentHP <= 0 && !isDead)
        {
            Die();
        }
    }
    // decrease heatlh
    public void TakeDamage(int amount)
    {
        if(isDead) return;
        if (amount <= 0) return;
        currentHP -= amount;
        onDamage?.Invoke(amount);
        if (currentHP <= 0) Die();
    }

    // increase health
    public void Heal(int amount)
    {
        if (amount <= 0) return;
        currentHP = Mathf.Min(maxHP, currentHP + amount);
    }

    //die
    public void Die()
    {
        // double checks because of bug where one death was counting multiple times
        if(isDead) return;
        isDead = true;
        onDeath?.Invoke();
        // if player dies end game
        if(gameObject.tag == "Player")
        {
            RoundManager.Instance.OnPlayerDeath();
            Instantiate(gravestone, transform.position, Quaternion.identity);
        }
        //delete whatever died
      Destroy(gameObject);
    }

    public void ResetHealth()
    {
        currentHP = maxHP;
        isDead = false;
    }
}
