using System.Collections;
using UnityEngine;

public class BuildingPlacement : MonoBehaviour
{
    public static BuildingPlacement Instance;
    public GameObject barbedWirePrefab;
    public GameObject bearTrapPrefab;
    public GameObject turretPrefab;
    public GameObject upgradedTurretPrefab;
    public GameObject soliderPrefab;
    public GameObject dummybarbedWire;
    public GameObject dummyBearTrap;
    public GameObject dummyturretPrefab;
    public GameObject dummyupgradedTurretPrefab;
    public GameObject dummySoliderPrefab;
    public AudioClip TurretBuildSound;
    public AudioClip barbedWire;
    public AudioClip bearTrap;

    public bool placing = false;
    public GameObject BuyMenu;
    public int cost;
    private GameObject chosenPrefab = null;
    
    
    private void Awake()
    {   
        Instance = this;
        // hide menu at start
        BuyMenu.SetActive(false);
    }
    void Update()
    {

        if (RoundManager.Instance == null) return;

        // must be in prep to build, and bring up build menu with T
        if (RoundManager.Instance.inPrep && Input.GetKeyDown(KeyCode.T))
        {
            placing = !placing;
            BuyMenu.SetActive(placing);
        }

        if (placing)
        {
            // if in menu and the round starts then exit the menu
            if(RoundManager.Instance.inPrep == false)
            {
                placing = false; 
                BuyMenu.SetActive(placing);
            }
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0f;
            transform.position = mousePos;
            RoundManager roundManager = RoundManager.Instance;
            if (chosenPrefab != null && Input.GetMouseButtonDown(0) && roundManager.gold >=cost)
            {
                // subtract cost of build
                roundManager.gold -= cost;
                // place it where the player clicked
                Instantiate(chosenPrefab, mousePos, Quaternion.identity);
                // offset for race condition 
                StartCoroutine(placingOffTimeoffset());
                // hide menu after place
                BuyMenu.SetActive(false);
                //reset chosen prefab
                chosenPrefab = null;
            }
        }
    }
    // for race condtion between shooting and building 
    public IEnumerator placingOffTimeoffset()
    {
        yield return new WaitForSeconds(0.1f);
        placing = false;
    }
    // follow cursor with slightly transparent prefab
    void buildCursorFollow(GameObject dummyPrefab)
    {
        GameObject cursorObj = Instantiate(dummyPrefab);
        StartCoroutine(FollowCursor(cursorObj));
    }

    // once we click to place we can delete the dummy object bc real one will be in its place
    public IEnumerator FollowCursor(GameObject cursorObj)
    {
        while (placing)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0f;
            cursorObj.transform.position = mousePos;
            yield return null;
        }
        Destroy(cursorObj);
    }
    // Selections for various builds
    public void SelectBarbedWire()
    {
        if(RoundManager.Instance.gold >=25) {
            cost = 25;
            chosenPrefab = barbedWirePrefab;
            Debug.Log("Barbed Wire selected.");
            buildCursorFollow(dummybarbedWire);
        }
        else
        {
            Debug.Log("Not enough gold to select barbed wire.");
            UIManager.Instance.StartCoroutine(UIManager.Instance.ShowInsufFunds());
            
        }
    }
    public void SelectBearTrap()
    {
        if(RoundManager.Instance.gold >=50) {
            cost = 50;
            chosenPrefab = bearTrapPrefab;
            Debug.Log("Bear Trap selected.");
            buildCursorFollow(dummyBearTrap);
        }
        else
        {
            Debug.Log("Not enough gold to select bear trap.");
            UIManager.Instance.StartCoroutine(UIManager.Instance.ShowInsufFunds());
            
        }
    }
    public void SelectBasicTurret()
    {
        if(RoundManager.Instance.gold >=250) {
            cost = 250;
            chosenPrefab = turretPrefab;
            Debug.Log("Basic turret selected.");
            buildCursorFollow(dummyturretPrefab);
        }
        else
        {
            Debug.Log("Not enough gold to select basic turret.");
            UIManager.Instance.StartCoroutine(UIManager.Instance.ShowInsufFunds());
            
        }
    }
    public void SelectUpgradedTurret()
    {
        if(RoundManager.Instance.gold >= 500) {
            cost = 500;
            chosenPrefab = upgradedTurretPrefab;
            Debug.Log("Upgraded turret selected.");
            buildCursorFollow(dummyupgradedTurretPrefab);
            
        }
        else
        {
            Debug.Log("Not enough gold to select upgraded turret.");
            UIManager.Instance.StartCoroutine(UIManager.Instance.ShowInsufFunds());
        }
    }
    public void SelectSolider()
    {
        if(RoundManager.Instance.gold >= 1000) {
            cost = 1000;
            chosenPrefab = soliderPrefab;
            Debug.Log("solider selected.");
            buildCursorFollow(dummySoliderPrefab);
            
        }
        else
        {
            Debug.Log("Not enough gold to select solider.");
            UIManager.Instance.StartCoroutine(UIManager.Instance.ShowInsufFunds());
        }
    }
}

