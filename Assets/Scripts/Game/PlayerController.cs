using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float thrustForce = 5f;
    public float rotationSpeed = 200f;
    public float maxVelocity = 8f;
    
    [Header("Shooting Settings")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 15f;
    public float fireRate = 0.2f;
    
    [Header("Input")]
    public PlayerInputActions inputActions;
    
    [Header("Visual Effects")]
    public ParticleSystem thrustParticles;
    public AudioClip thrustSound;
    public AudioClip shootSound;
    
    private Rigidbody2D rb;
    private AudioSource audioSource;
    private float lastFireTime;
    private bool isThrusting = false;
    private bool isShooting = false;
    private Vector2 movementInput;

    private bool isInvincible = false;
    private float invincibilityDuration = 2f;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        // Create input actions if not assigned
        if (inputActions == null)
            inputActions = new PlayerInputActions();
    }

    void OnEnable()
    {
        // Enable input actions and subscribe to events
        inputActions.Gameplay.Enable();
        inputActions.Gameplay.Movement.performed += OnMovement;
        inputActions.Gameplay.Movement.canceled += OnMovement;
        inputActions.Gameplay.Thrust.performed += OnThrustStarted;
        inputActions.Gameplay.Thrust.canceled += OnThrustStopped;
        inputActions.Gameplay.Shoot.performed += OnShootStarted;
        inputActions.Gameplay.Shoot.canceled += OnShootStopped;
    }

    void OnDisable()
    {
        // Unsubscribe from events and disable input actions
        inputActions.Gameplay.Movement.performed -= OnMovement;
        inputActions.Gameplay.Movement.canceled -= OnMovement;
        inputActions.Gameplay.Thrust.performed -= OnThrustStarted;
        inputActions.Gameplay.Thrust.canceled -= OnThrustStopped;
        inputActions.Gameplay.Shoot.performed -= OnShootStarted;
        inputActions.Gameplay.Shoot.canceled -= OnShootStopped;
        inputActions.Gameplay.Disable();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();

        // Ensure the ship wraps around screen edges
        GetComponent<ScreenWrapper>().enabled = true;
        
        StartInvincibility();
    }

    void Update()
    {
        if (!GameManager.Instance.IsGameOver())
        {
            HandleMovement();
            HandleShooting();
            HandleThrustEffects();
        }
        UpdateInvincibility();
    }
    // Input Event Handlers
    void OnMovement(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
    }

    void OnThrustStarted(InputAction.CallbackContext context)
    {
        isThrusting = true;
    }

    void OnThrustStopped(InputAction.CallbackContext context)
    {
        isThrusting = false;
    }

    void OnShootStarted(InputAction.CallbackContext context)
    {
        isShooting = true;
    }

    void OnShootStopped(InputAction.CallbackContext context)
    {
        isShooting = false;
    }

    void HandleMovement()
    {
        // Rotation based on horizontal input
        if (movementInput.x != 0)
        {
            float rotation = -movementInput.x * rotationSpeed * Time.deltaTime;
            transform.Rotate(0, 0, rotation);
        }
        
        // Thrust
        if (isThrusting)
        {
            Vector2 thrustDirection = (Vector2)transform.up;
            rb.AddForce(thrustDirection * thrustForce * Time.deltaTime * 50f);;
            
            // Limit max velocity
            if (rb.linearVelocity.magnitude > maxVelocity)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * maxVelocity;
            }
        }
    }

    void HandleShooting()
    {
        // Continuous shooting while button held
        if (isShooting && Time.time > lastFireTime + fireRate)
        {
            Shoot();
        }
    }

    void HandleThrustEffects()
    {
        if (thrustParticles != null)
        {
            if (isThrusting && !thrustParticles.isPlaying)
            {
                thrustParticles.Play();
                // if (audioSource && thrustSound)
                //     audioSource.PlayOneShot(thrustSound, 0.3f);
            }
            else if (!isThrusting && thrustParticles.isPlaying)
            {
                thrustParticles.Stop();
            }
        }
    }

    void Shoot()
    {
        if (bulletPrefab && firePoint)
        {
            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
            bulletRb.linearVelocity = (Vector2)(transform.up * bulletSpeed) + rb.linearVelocity;
            
            // if (audioSource && shootSound)
            //     audioSource.PlayOneShot(shootSound, 0.5f);
                
            lastFireTime = Time.time;
        }
    }

    void StartInvincibility()
    {
        isInvincible = true;
        Invoke(nameof(EndInvincibility), invincibilityDuration);
    }

    void EndInvincibility()
    {
        isInvincible = false;
    }

    void UpdateInvincibility()
    {
        if (isInvincible && spriteRenderer)
        {
            // Flashing effect during invincibility
            float alpha = Mathf.Sin(Time.time * 10f) * 0.5f + 0.5f;
            Color color = spriteRenderer.color;
            color.a = alpha;
            spriteRenderer.color = color;
        }
        else if (spriteRenderer)
        {
            // Ensure full opacity when not invincible
            Color color = spriteRenderer.color;
            color.a = 1f;
            spriteRenderer.color = color;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Asteroid") && !isInvincible && !GameManager.Instance.IsGameOver())
        {
            GameManager.Instance.PlayerHit();
        }
    }
}