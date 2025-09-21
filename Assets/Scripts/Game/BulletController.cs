using UnityEngine;

public class BulletController : MonoBehaviour
{
    public float lifetime = 3f;
    public float speed = 20f;
    
    void Start()
    {
        // Destroy bullet after lifetime
        Destroy(gameObject, lifetime);
        
        // Enable screen wrapping
        ScreenWrapper wrapper = GetComponent<ScreenWrapper>();
        if (wrapper) wrapper.enabled = true;
    }
}