using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;
    public float moveSpeed = 5f;
    public float slideSpeed = 8f;
    public float slideDuration = 0.5f;
    public float slideCooldown = 0.5f;
    public float jumpSpeed = 10f;
    public float jumpDuration = 0.4f;
    public float jumpCooldown = 0.6f;

    public Transform firePoint;
    public Weapon equippedWeapon;
    public Health health;

    public Rigidbody2D rb;

    private Camera mainCam;
    private Vector2 moveInput;
    private bool isSliding = false;
    private float slideTimer = 0f;
    private float slideCooldownTimer = 0f;
    private Vector2 slideDirection;
    private bool isJumping = false;
    private float jumpTimer = 0f;
    private float jumpCooldownTimer = 0f;
    private Vector2 jumpDirection;
    private Vector3 originalScale;

    public AudioSource audioSource;
    public AudioSource footStepSource;
    public AudioClip walkingSound;
    void Awake()
    {
        Instance = this;
        rb = GetComponent<Rigidbody2D>();
        if (health == null) health = GetComponent<Health>();
    }

    void Start()
    {

        mainCam = Camera.main;
        originalScale = transform.localScale;
    }


    void Update()
    {
        // Update cooldown timers
        if (slideCooldownTimer > 0)
        {
            slideCooldownTimer -= Time.deltaTime;
        }
        if (jumpCooldownTimer > 0)
        {
            jumpCooldownTimer -= Time.deltaTime;
        }

        //handle jumping timer
        if (isJumping)
        {
            jumpTimer -= Time.deltaTime;

            //make it look like the player is jumping by making him bigger
            float jumpProgress = 1f - (jumpTimer / jumpDuration);
            float scaleMultiplier = 1f + (Mathf.Sin(jumpProgress * Mathf.PI) * 0.2f);
            transform.localScale = originalScale * scaleMultiplier;

            if (jumpTimer <= 0)
            {
                EndJump();
            }
        }
        //handle sliding timer
        else if (isSliding)
        {
            slideTimer -= Time.deltaTime;
            if (slideTimer <= 0)
            {
                EndSlide();
            }
        }
        else
        {
            //normal movement input
            moveInput.x = Input.GetAxisRaw("Horizontal");
            moveInput.y = Input.GetAxisRaw("Vertical");

            //check for jump input space
            if (Input.GetKeyDown(KeyCode.Space) && jumpCooldownTimer <= 0 && moveInput.magnitude > 0.1f)
            {
                StartJump();
            }
            //ceck for slide input shift
            else if (Input.GetKeyDown(KeyCode.LeftShift) && slideCooldownTimer <= 0 && moveInput.magnitude > 0.1f)
            {
                StartSlide();
            }
        }

        AimAtMouse();


        //can't shoot while sliding or jumping or while in build mode or while in weapon menu
        bool isPlacing = BuildingPlacement.Instance != null && BuildingPlacement.Instance.placing;
        bool inWeaponMenu = WeaponManagement.Instance != null && WeaponManagement.Instance.inWeaponBuyMenu;
        if (!inWeaponMenu  && !isPlacing && !isSliding && !isJumping && equippedWeapon != null )
        {
            // all guns other than rifle and minigun must be shot with one click each so you can just hold to shoot
            if (Weapon.Instance?.WeaponType !=2 && Weapon.Instance?.WeaponType !=3 && Input.GetKeyDown(KeyCode.Mouse0))
            {
                equippedWeapon.TryFire(firePoint);
            }
            // if we have a minigun or ar then we can hold shoot to full auto
            else if((Weapon.Instance.WeaponType ==2 || Weapon.Instance.WeaponType ==3) &&Input.GetKey(KeyCode.Mouse0))
            {
                equippedWeapon.TryFire(firePoint);
            }
            {

            }
        }
    }

    void FixedUpdate()
    {
        if (isJumping)
        {
            //move in jump direction
            rb.velocity = jumpDirection * jumpSpeed;
        }
        else if (isSliding)
        {
            //move in slide direction
            rb.velocity = slideDirection * slideSpeed;
        }
        else
        {
            //normal movement
            rb.velocity = moveInput.normalized * moveSpeed;
            // play footsteps
            //only plays when movement is not trivial
            // also is nice bc when slowing down or first moving the sound is not abrupt
            if(rb.velocity.magnitude >0.1f)
            {
                if(!footStepSource.isPlaying)
                {
                    footStepSource.PlayOneShot(walkingSound,0.9f);
                }
            }
            else
            {
                footStepSource.Stop();
            }
        }
    }

    void StartSlide()
    {
        isSliding = true;
        slideTimer = slideDuration;
        slideCooldownTimer = slideCooldown;

        //store the direction we're sliding in
        slideDirection = moveInput.normalized;

        

    }

    void EndSlide()
    {
        isSliding = false;


    }

    void StartJump()
    {
        isJumping = true;
        jumpTimer = jumpDuration;
        jumpCooldownTimer = jumpCooldown;

        //store the direction we're jumping in
        jumpDirection = moveInput.normalized;


    }

    void EndJump()
    {
        isJumping = false;

        //reset scale
        transform.localScale = originalScale;



    }

    
    void AimAtMouse()
    {
        if (mainCam == null) return;

        Vector3 mouse = mainCam.ScreenToWorldPoint(Input.mousePosition);
        Vector2 dir = mouse - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}