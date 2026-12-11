using UnityEngine;

public class Game : MonoBehaviour
{
    private static bool isGameRunning = false;

    public UI Ui;
    public AdPlacer AdPlacer;
    public BadAdPlacer BadAdPlacer;
    public GoodAdPlacer GoodAdPlacer;
    public GameObject Virus;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isGameRunning = false;
        StopPlacers();
    }

    void Update()
    {
        if (!isGameRunning)
        {
            return;
        }
        if(CountAds())
        {
            GameOver();
        }
        else if (Virus == null)
        {
            Win();
        }
    }
    
    public static void StartGame()
    {
        isGameRunning = true;
        FindFirstObjectByType<Game>().StartPlacers();
    }

    private void StartPlacers()
    {
        AdPlacer.StartPlacing();
        BadAdPlacer.StartPlacing();
        GoodAdPlacer.StartPlacing();
    }

    private void StopPlacers()
    {
        AdPlacer.StopPlacing();
        BadAdPlacer.StopPlacing();
        GoodAdPlacer.StopPlacing();
    }
    public static bool IsGameRunning()
    {
        return isGameRunning;
    }

    private bool CountAds()
    {
        GameObject[] ads = GameObject.FindGameObjectsWithTag("Ad");

        int count = 0;

        foreach (GameObject ad in ads)
        {
            Renderer r = ad.GetComponentInChildren<Renderer>();

            if (r != null && r.isVisible)
            {
                count++;
            }
        }

        return count >= 25;
    }
    public void GameOver()
    {
        isGameRunning = false;
        Ui.ShowLoseScreen();
        StopPlacers();
        GameObject[] ads = GameObject.FindGameObjectsWithTag("Ad");

        foreach (GameObject ad in ads)
        {
            Destroy(ad);
        }
    }

    public void Win()
    {
        isGameRunning = false;
        Ui.ShowWinScreen();
        StopPlacers();
        GameObject[] ads = GameObject.FindGameObjectsWithTag("Ad");
        foreach (GameObject ad in ads)
        {
            Destroy(ad);
        }
    }

    
}
