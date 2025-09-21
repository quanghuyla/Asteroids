using UnityEngine;

public class ScreenWrapper : MonoBehaviour
{
    private Camera mainCamera;
    private float screenWidth;
    private float screenHeight;
    
    void Start()
    {
        mainCamera = Camera.main;
        UpdateScreenBounds();
    }
    
    void UpdateScreenBounds()
    {
        if (mainCamera)
        {
            screenHeight = mainCamera.orthographicSize;
            screenWidth = screenHeight * mainCamera.aspect;
        }
    }
    
    void Update()
    {
        Vector3 pos = transform.position;
        bool wrapped = false;
        
        // Horizontal wrapping
        if (pos.x > screenWidth)
        {
            pos.x = -screenWidth;
            wrapped = true;
        }
        else if (pos.x < -screenWidth)
        {
            pos.x = screenWidth;
            wrapped = true;
        }
        
        // Vertical wrapping
        if (pos.y > screenHeight)
        {
            pos.y = -screenHeight;
            wrapped = true;
        }
        else if (pos.y < -screenHeight)
        {
            pos.y = screenHeight;
            wrapped = true;
        }
        
        if (wrapped)
        {
            transform.position = pos;
        }
    }
}