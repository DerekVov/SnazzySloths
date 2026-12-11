using UnityEngine;
using System.Collections;

public class BadAdPlacer : MonoBehaviour
{
    // Need bad Ad prefab to generate bad ads
    public GameObject BadAdPrefab;
    private bool isOkToCreate = false; // are we good to make prefabs
    private bool isActive = false;
    public void StartPlacing()
    {
        isOkToCreate = true;
        isActive = true;
    }
    public void StopPlacing()
    {
        isActive = false;
        isOkToCreate = false;
    }
    
    void Update()
    {
        if (!isActive)
        {
            return;
        }
        if (isOkToCreate) // if we good, then start generating bad ads
        {
            StartCoroutine(CountDownUntilCreation());
        }
        
    }
    IEnumerator CountDownUntilCreation() //Instead of tracking despawn this one tracks spawn
    {
        isOkToCreate = false;
        float secondsToWait = Random.Range(GameParameters.BadAdMinSecondsToWait,GameParameters.BadAdMaxSecondsToWait);
        yield return new WaitForSeconds(secondsToWait);
        Place();
        isOkToCreate = true;
    }

    private void Place() // place bad ads in these parameters
    {
        float randomX = Random.Range(-4f, 4f);
        float randomY = Random.Range(-2f, 2f);
        Instantiate(BadAdPrefab, new Vector3(randomX, randomY, 10), Quaternion.identity);
    }
}
