using UnityEngine;
using System.Collections;

public class GoodAdPlacer : MonoBehaviour
{
    // need good ad prefab to generate good ads
    public GameObject GoodAdPrefab;
    private bool isOkToCreate = false;
    private bool isActive = false;
    private Coroutine createRoutine;

    public void StartPlacing()
    {
        isOkToCreate = true;
        isActive = true;
    }
    public void StopPlacing()
    {
        isActive = false;
        isOkToCreate = false;
        if (createRoutine != null)
        {
            StopCoroutine(createRoutine);
        }
    }
    void Update()
    {
        if (!isActive)
        {
            return;
        }
        if (isOkToCreate)
        {
            createRoutine = StartCoroutine(CountDownUntilCreation());
        }
        
    }
    IEnumerator CountDownUntilCreation() //Instead of tracking despawn this one tracks spawn
    {
        isOkToCreate = false;
        float secondsToWait = Random.Range(GameParameters.GoodAdMinSecondsToWait,GameParameters.GoodAdMaxSecondsToWait);
        yield return new WaitForSeconds(secondsToWait);
        Place();
        isOkToCreate = true;
    }

    private void Place() //Place good ad's in this space
    {
        float randomX = Random.Range(-4.5f, 4.5f);
        float randomY = Random.Range(-2f, 2f);
        Instantiate(GoodAdPrefab, new Vector3(randomX, randomY, 10), Quaternion.identity);
    }
}
