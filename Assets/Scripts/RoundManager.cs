using UnityEngine;
using System.Collections;
using Cinemachine;


public class RoundManager : MonoBehaviour
{
    public static RoundManager Instance;
    public CinemachineVirtualCamera cam;
    public int roundNumber = 0;
    public bool inPrep = true;
    public int gold = 100;
    public PlayerController player;
    public SpawnManager spawnManager;
    public int baseEnemies = 2;

    public GameObject AmmoPrefab;
    public GameObject HealthPackPrefab;
    private bool waitingForPlayer = false;
    int enemiesKilled = 0;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        BeginPrep();
    }

    void Update()
    {
        // Listen for player input to start next round
        if (inPrep && waitingForPlayer && Input.GetKeyDown(KeyCode.F))
        {
            StartRound();
        }
    }

    public void BeginPrep()
    {
        inPrep = true;
        waitingForPlayer = true;
        roundNumber++;

    }


    public void StartRound()
    {
        // dont start round if in prep
        if (!inPrep) return;

        // getout of prep
        inPrep = false;
        // no longer waiting for player to start
        waitingForPlayer = false;
        // the amount of zombies increase every round 
        int enemiesToSpawn = Mathf.RoundToInt(baseEnemies + (roundNumber - 1) * 2f);

        spawnManager.StartSpawning(enemiesToSpawn, roundNumber);

        StartCoroutine(WatchForRoundEnd());
    }

    IEnumerator WatchForRoundEnd()
    {
        // Wait for all zombies to die
        while (spawnManager.activeEnemies > 0)
        {
            yield return new WaitForSeconds(0.5f);
        }
        // gold reward for completion
        gold += 20 + roundNumber * 5;

        yield return new WaitForSeconds(1f);
        BeginPrep();
    }

    public void OnEnemyKilled(int goldReward, Vector2 pos)
    {
        // get gold upon eahc kill
        gold += goldReward;
        enemiesKilled++;
        spawnManager.NotifyEnemyDeath();
        float dropRNG = Random.value;
        // 20% chance drop health pack
        if (dropRNG < 0.20f)
        {
            SpawnManager.Instance?.SpawnAt(pos,HealthPackPrefab);
            Debug.Log("Health Pack Dropped");
        }
        // 20% to drop ammo
        if (dropRNG> 0.80f)
        {
            SpawnManager.Instance?.SpawnAt(pos, AmmoPrefab);
            Debug.Log("Ammo Pack Dropped");
        }
    }

    public void OnPlayerDeath()
    {
        // when player dies hide hid
        UIManager.Instance.HUD.SetActive(false);
        // show end game stats
        UIManager.Instance.showGameOver(enemiesKilled, roundNumber);
        UIManager.Instance.gameOver.SetActive(true);
        // do cool zoom effect 
        StartCoroutine(deathZoom());
    }

    public IEnumerator deathZoom() 
    {
        float start = cam.m_Lens.OrthographicSize;
        float elapsed = 0f;
        float duration = 15f;
        while (elapsed < duration)
        {
            // zooms in to 1f size 
            cam.m_Lens.OrthographicSize = Mathf.Lerp(start, 1f, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
    }
}
