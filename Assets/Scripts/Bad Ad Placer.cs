using UnityEngine;
using System.Collections;

public class BadAdPlacer : MonoBehaviour
{
    // Need bad Ad prefab to generate bad ads
    public GameObject BadAdPrefab;
    private bool isOkToCreate = true; // are we good to make prefabs

    
    void Update()
    {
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
        float randomX = Random.Range(-6.5f, 6.5f);
        float randomY = Random.Range(-3.5f, 3.5f);
        Instantiate(BadAdPrefab, new Vector3(randomX, randomY, 10), Quaternion.identity);
    }
}
