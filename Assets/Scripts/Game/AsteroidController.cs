using UnityEngine;

public class AsteroidController : MonoBehaviour
{
    [Header("Asteroid Settings")]
    public AsteroidSize asteroidSize = AsteroidSize.Large;
    public float minSpeed = 1f;
    public float maxSpeed = 5f;
    public float rotationSpeed = 50f;
    public int scoreValue = 10;
    
    [Header("Split Settings")]
    public GameObject mediumAsteroidPrefab;
    public GameObject smallAsteroidPrefab;
    public int splitCount = 2;
    
    [Header("Visual Variety")]
    public Color[] possibleColors;
    public Sprite[] asteroidSprites;
    
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    public enum AsteroidSize
    {
        Large,
        Medium,
        Small
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        InitializeAsteroid();
        SetRandomAppearance();
        SetRandomMovement();
        
        // Enable screen wrapping
        GetComponent<ScreenWrapper>().enabled = true;
    }

    void InitializeAsteroid()
    {
        // Set different properties based on size
        switch (asteroidSize)
        {
            case AsteroidSize.Large:
                transform.localScale = Vector3.one * Random.Range(1.2f, 1.8f);
                scoreValue = 20;
                break;
            case AsteroidSize.Medium:
                transform.localScale = Vector3.one * Random.Range(0.8f, 1.2f);
                scoreValue = 50;
                break;
            case AsteroidSize.Small:
                transform.localScale = Vector3.one * Random.Range(0.4f, 0.8f);
                scoreValue = 100;
                break;
        }
    }

    void SetRandomAppearance()
    {
        // Random color if available
        if (possibleColors.Length > 0)
        {
            spriteRenderer.color = possibleColors[Random.Range(0, possibleColors.Length)];
        }
        
        // Random sprite if available
        if (asteroidSprites.Length > 0)
        {
            spriteRenderer.sprite = asteroidSprites[Random.Range(0, asteroidSprites.Length)];
        }
        
        // Random rotation
        transform.rotation = Quaternion.Euler(0, 0, Random.Range(0, 360));
    }

    void SetRandomMovement()
    {
        // Random direction and speed
        Vector2 randomDirection = Random.insideUnitCircle.normalized;
        float randomSpeed = Random.Range(minSpeed, maxSpeed);
        rb.linearVelocity = randomDirection * randomSpeed;
        
        // Random angular velocity
        rb.angularVelocity = Random.Range(-rotationSpeed, rotationSpeed);
    }

    void Update()
    {
        // Continuous rotation for visual appeal
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            // Destroy bullet
            Destroy(other.gameObject);
            
            // Add score
            GameManager.Instance.AddScore(scoreValue);
            
            // Split asteroid if not small
            if (asteroidSize != AsteroidSize.Small)
            {
                SplitAsteroid();
            }
            
            // Destroy this asteroid
            Destroy(gameObject);
        }
    }

    void SplitAsteroid()
    {
        GameObject prefabToSpawn = null;
        AsteroidSize newSize = AsteroidSize.Small;
        
        if (asteroidSize == AsteroidSize.Large && mediumAsteroidPrefab)
        {
            prefabToSpawn = mediumAsteroidPrefab;
            newSize = AsteroidSize.Medium;
        }
        else if (asteroidSize == AsteroidSize.Medium && smallAsteroidPrefab)
        {
            prefabToSpawn = smallAsteroidPrefab;
            newSize = AsteroidSize.Small;
        }
        
        if (prefabToSpawn)
        {
            for (int i = 0; i < splitCount; i++)
            {
                Vector3 spawnPosition = transform.position + (Vector3)(Random.insideUnitCircle * 0.5f);
                GameObject newAsteroid = Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);
                
                AsteroidController newController = newAsteroid.GetComponent<AsteroidController>();
                if (newController)
                {
                    newController.asteroidSize = newSize;
                }
            }
        }
    }
}