using UnityEngine;
using TMPro;
using System.Collections;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public TMP_Text roundText;
    public TMP_Text ammoText;
    public TMP_Text phaseText;
    public TMP_Text goldText;
    public TMP_Text HPText;
    public TMP_Text zombiesRemaining;
    public TMP_Text insufficientFunds;
    public TMP_Text insufficientFundsforWeapon;
    public bool Reloading = false;
    public GameObject HUD;
    public GameObject gameOver;
    public TMP_Text rounds;
    public TMP_Text killCount;
    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        // hide some ui at start
        gameOver.SetActive(false);
        insufficientFunds.gameObject.SetActive(false);
    }

    void Update()
    {
        var roundMan = RoundManager.Instance;
        var spawnMan = SpawnManager.Instance;
        if (roundMan == null) return;

        // hud stuff that always shows
        roundText.text = $"Round: {roundMan.roundNumber}";
        if(Weapon.Instance.ammoLoaded <= 0)
        {
            ammoText.text = $"RELOAD! 0 / {Weapon.Instance.totalAmmo}";
        }
        else
        {
            ammoText.text = $"{Weapon.Instance.ammoLoaded} / {Weapon.Instance.totalAmmo}";
        }
        if (Reloading)
        {
            ammoText.text = $"RELOADING...";
        }
        goldText.text = $"{roundMan.gold}";
        phaseText.text = roundMan.inPrep ? "PREP PHASE (Press F to Start)" : "COMBAT PHASE";
        HPText.text = $"{roundMan.player.health.currentHP}";
        zombiesRemaining.text = $"{spawnMan.activeEnemies}";
         

    }
    // upon death
    public void showGameOver(int enemiesKilled, int Roundslasted)
    {

        rounds.text = $"You Survived {Roundslasted} rounds";
        killCount.text = $"You and your defenses killed {enemiesKilled} zombies";
    }
    // when you dont have enough money to buy a build show insuf funds
    public IEnumerator ShowInsufFunds()
    {
         insufficientFunds.gameObject.SetActive(true);
         yield return new WaitForSeconds(2f);
         insufficientFunds.gameObject.SetActive(false);
    }
    // same but for weapons
    public IEnumerator ShowInsufFundsWeapon()
    {
        insufficientFundsforWeapon.gameObject.SetActive(true);
        yield return new WaitForSeconds(2f);
        insufficientFundsforWeapon.gameObject.SetActive(false);
    }
    
}
