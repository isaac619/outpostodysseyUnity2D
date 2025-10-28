using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WeaponManagement : MonoBehaviour
{
    public GameObject weaponBuyMenu;
    public GameObject Player;
    public bool inWeaponBuyMenu = false;
    public bool shotgunClicked = false;
    public bool rifleClicked = false;
    public bool pistolClicked = false;
    public bool minigunClicked = false;
    public bool raygunClicked = false;
    public static WeaponManagement Instance;
    public SpriteRenderer playerSprite;
    public Sprite pistolSprite;
    public Sprite shotgunSprite;
    public Sprite rifleSprite;
    public Sprite minigunSprite;
    public Sprite raygunSprite;
    bool inBuyArea;
    int cost;
    public TMP_Text PistolText;
    public TMP_Text ShotgunText;
    public TMP_Text RifleText;
    public TMP_Text minigunText;
    public TMP_Text raygunText;
    public Image pistolAmmo;
    public Image pistol;
    public Image rifleAmmo;
    public Image rifle;
    public Image shotgunAmmo;
    public Image shotgun;
    public Image minigunAmmo;
    public Image minigun;
    public Image raygunAmmo;
    public Image raygun;
    public AudioClip PistolFireSound;
    public AudioClip PistolreloadSound;
    public AudioClip ShotgunFireSound;
    public AudioClip ShotgunreloadSound;
    public AudioClip RifleFireSound;
    public AudioClip RiflereloadSound;
    public AudioClip MinigunFireSound;
    public AudioClip MinigunreloadSound;
    public AudioClip RaygunFireSound;
    public AudioClip RaygunreloadSound;
    public AudioClip buySound;


    void Awake()
    {
        Instance = this;
        weaponBuyMenu.SetActive(false); 
    }

    void Update()
    {   
        // set default sounds for starter gun
        if (Weapon.Instance != null && Weapon.Instance.fireSound == null)
        {
            Weapon.Instance.fireSound = PistolFireSound;
            Weapon.Instance.reloadSound = PistolreloadSound;
        }
        //Update prices based on whether or not your buying ammo only or the whole gun
            UpdatePricesAndUI();
        // in the buy grid
        inBuyArea = BuyGrid.instance.inArea;
        // if you walk out of the buy grid then close the buy menu 
        if(inWeaponBuyMenu && !inBuyArea)
        {
            weaponBuyMenu.SetActive(false);
            inWeaponBuyMenu = false;
        }
        // if in buy Area and press b then open buy menu
        if(inBuyArea && Input.GetKeyDown(KeyCode.B)) 
        {   
            inWeaponBuyMenu = !inWeaponBuyMenu;
            weaponBuyMenu.SetActive(inWeaponBuyMenu);
        }
        // while in buy menu if you click the weapon you want then change settings and visuals to match that 
        if (inWeaponBuyMenu)
        {
            if (pistolClicked)
            {
                RoundManager.Instance.gold -= cost;
                Debug.Log("pistol PURCHASED");
                weaponBuyMenu.SetActive(false);
                playerSprite.sprite = pistolSprite;
                pistolClicked = false;
                inWeaponBuyMenu = false;
                Weapon.Instance.shotgunFireType =false;
                Weapon.Instance.damage = 15;
                Weapon.Instance.fireRate =4f;
                Weapon.Instance.WeaponType = 0;
                Weapon.Instance.ammoLoaded = 10;
                Weapon.Instance.totalAmmo = 40;
                Weapon.Instance.fireSound = PistolFireSound;
                Weapon.Instance.reloadSound = PistolreloadSound;
                RoundManager.Instance.player.audioSource.PlayOneShot(buySound);
                //buy shotgun
            }
            if (shotgunClicked)
            {
                RoundManager.Instance.gold -= cost;
                Debug.Log("SHOTGUN PURCHASED");
                weaponBuyMenu.SetActive(false);
                playerSprite.sprite = shotgunSprite;
                shotgunClicked = false;
                inWeaponBuyMenu = false;
                Weapon.Instance.shotgunFireType = true;
                Weapon.Instance.damage = 35;
                Weapon.Instance.fireRate =1f;
                Weapon.Instance.WeaponType = 1;
                Weapon.Instance.ammoLoaded = 5;
                Weapon.Instance.totalAmmo = 25;
                Weapon.Instance.fireSound = ShotgunFireSound;
                Weapon.Instance.reloadSound = ShotgunreloadSound;
                RoundManager.Instance.player.audioSource.PlayOneShot(buySound);
                //buy shotgun
            }
            if (rifleClicked)
            {
                RoundManager.Instance.gold -= cost;
                Debug.Log("rifle PURCHASED");
                weaponBuyMenu.SetActive(false);
                playerSprite.sprite = rifleSprite;
                rifleClicked= false;
                inWeaponBuyMenu = false;
                Weapon.Instance.shotgunFireType = false;
                Weapon.Instance.damage = 45;
                Weapon.Instance.fireRate =6f;
                Weapon.Instance.WeaponType = 2;
                Weapon.Instance.ammoLoaded = 30;
                Weapon.Instance.totalAmmo = 120;
                Weapon.Instance.fireSound = RifleFireSound;
                Weapon.Instance.reloadSound = RiflereloadSound;
                RoundManager.Instance.player.audioSource.PlayOneShot(buySound);
                //buy rifle 
            }
            if (minigunClicked)
            {
                RoundManager.Instance.gold -= cost;
                Debug.Log("minigun PURCHASED");
                weaponBuyMenu.SetActive(false);
                playerSprite.sprite = minigunSprite;
                minigunClicked= false;
                inWeaponBuyMenu = false;
                Weapon.Instance.shotgunFireType = false;
                Weapon.Instance.damage = 30;
                Weapon.Instance.fireRate =20f;
                Weapon.Instance.WeaponType = 3;
                Weapon.Instance.ammoLoaded = 250;
                Weapon.Instance.totalAmmo = 1000;
                Weapon.Instance.fireSound = MinigunFireSound;
                Weapon.Instance.reloadSound = MinigunreloadSound;
                RoundManager.Instance.player.audioSource.PlayOneShot(buySound);
                //buyminigun 
            }
            if (raygunClicked)
            {
                RoundManager.Instance.gold -= cost;
                Debug.Log("raygun PURCHASED");
                weaponBuyMenu.SetActive(false);
                playerSprite.sprite = raygunSprite;
                raygunClicked= false;
                inWeaponBuyMenu = false;
                Weapon.Instance.shotgunFireType = false;
                Weapon.Instance.damage = 200;
                Weapon.Instance.fireRate =8f;
                Weapon.Instance.WeaponType = 4;
                Weapon.Instance.ammoLoaded = 25;
                Weapon.Instance.totalAmmo = 150;
                Weapon.Instance.fireSound = RaygunFireSound;
                Weapon.Instance.reloadSound = RaygunreloadSound;
                //Weapon.Instance.fireSound = 
                //buy raygun
                RoundManager.Instance.player.audioSource.PlayOneShot(buySound);
            }
        }

    }
    //in game buttons for icons in buy menu that correlate to here
    public void SelectPistol()
    {
        if(Weapon.Instance.WeaponType == 0) {
            cost = 50;
        }
        else
        {
            cost = 150;
        }
        if (RoundManager.Instance.gold >= cost)
        {
            pistolClicked = true;
        }
        else
        {
            UIManager.Instance.StartCoroutine(UIManager.Instance.ShowInsufFundsWeapon());
        }
            return;
    }
    public void SelectShotgun()
    {
        if(Weapon.Instance.WeaponType == 1) {
            cost = 100;
        }
        else
        {
            cost = 250;
        }
        if (RoundManager.Instance.gold >= cost)
        {
            shotgunClicked = true;
        }
        else
        {
            UIManager.Instance.StartCoroutine(UIManager.Instance.ShowInsufFundsWeapon());
        }
        return;
    }
    public void SelectRifle()
    {
        if(Weapon.Instance.WeaponType == 2) {
            cost = 200;
        }
        else
        {
            cost = 500;
        }
        if (RoundManager.Instance.gold>= cost) {
            rifleClicked= true;
        }
        else
        {
            Debug.Log("Not enough gold to select rifle.");
            UIManager.Instance.StartCoroutine(UIManager.Instance.ShowInsufFundsWeapon());
        }
            return;
    }
    public void SelectMinigun()
    {
        if(Weapon.Instance.WeaponType == 3) {
            cost = 500;
        }
        else
        {
            cost = 1000;
        }
        if (RoundManager.Instance.gold>= cost) {
            minigunClicked= true;
        }
        else
        {
            UIManager.Instance.StartCoroutine(UIManager.Instance.ShowInsufFundsWeapon());
        }
            return;
    }
    public void SelectRaygun()
    {
        if(Weapon.Instance.WeaponType == 4) {
            cost = 500;
        }
        else
        {
            cost = 1000;
        }
        if (RoundManager.Instance.gold>= cost) {
            raygunClicked= true;
        }
        else
        {
            UIManager.Instance.StartCoroutine(UIManager.Instance.ShowInsufFundsWeapon());
        }
            return;
    }
    // if you are buying ammo only sell it cheaper and show the new price along with a picture of ammo on the button
    public void UpdatePricesAndUI()
    {
        if (Weapon.Instance?.WeaponType == 0)
        {
            PistolText.text = ("Pistol Ammo\n  50 Gold");
            pistolAmmo.enabled = true;
            pistol.enabled = false;
        }
        else
        {
            PistolText.text = ("Pistol \n  150 Gold");
            pistol.enabled = true;
            pistolAmmo.enabled = false;
        }
        if (Weapon.Instance.WeaponType == 1)
        {
            ShotgunText.text = ("Shotgun Ammo\n  100 Gold");
            shotgunAmmo.enabled = true;
            shotgun.enabled = false;
        }
        else
        {
            ShotgunText.text = ("Shotgun\n  250 Gold");
            shotgun.enabled = true;
            shotgunAmmo.enabled = false;
        }
        if (Weapon.Instance.WeaponType == 2)
        {
            RifleText.text = ("Rifle Ammo\n  200 Gold");
            rifleAmmo.enabled = true;
            rifle.enabled = false;
        }
        else
        {
            RifleText.text = ("Assault Rifle\n  500 Gold");
            rifle.enabled = true;  
            rifleAmmo.enabled = false;
        }
        if (Weapon.Instance.WeaponType == 3)
        {
            minigunText.text = ("Minigun Ammo\n  500 Gold");
            minigunAmmo.enabled = true;
            minigun.enabled = false;
        }
        else
        {
            minigunText.text = ("Minigun\n  1000 Gold");
            minigun.enabled = true;  
            minigunAmmo.enabled = false;
        }
        if (Weapon.Instance.WeaponType == 4)
        {
            raygunText.text = ("Raygun Ammo\n  500 Gold");
            raygunAmmo.enabled = true;
            raygun.enabled = false;
        }
        else
        {
            raygunText.text = ("Raygun\n  1500 Gold");
            raygun.enabled = true;  
            raygunAmmo.enabled = false;
        }

    }
}
