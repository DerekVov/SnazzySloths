using UnityEngine;

public class Game : MonoBehaviour
{
    private static bool isGameRunning = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public static void StartGame()
    {
        isGameRunning = true;
        
    }

    public static bool IsGameRunning()
    {
        return isGameRunning;
    }

    
}
