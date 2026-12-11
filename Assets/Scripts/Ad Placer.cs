using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdPlacer : MonoBehaviour
{
    // need ad prefab to generate ads
    public List<GameObject> Ads;
    private bool isOkToCreate = false;

    private bool isActive = false;
    private Coroutine createRoutine;
    // HELP I HAD SOME SENIORS TRY TO HELP SPAWN ADS IN BOUNDS IDK WHAT THIS IS
    [SerializeField] private GameObject adArea; 
    //JON PLEASE DON'T MAKE ME EXPLAIN WHAT A SERIALIZED FIELD IS I TRULY DON'T KNOW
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
        if (isOkToCreate) // is creation ok? then start spawning
        {
            createRoutine = StartCoroutine(CountDownUntilCreation());
        }
        
    }
    IEnumerator CountDownUntilCreation() //wait to spawn and regular ads don't have despawn timers
    {
        isOkToCreate = false;
        float secondsToWait = Random.Range(GameParameters.AdMinSecondsToWait,GameParameters.AdMaxSecondsToWait);
        yield return new WaitForSeconds(secondsToWait);
        Place();
        isOkToCreate = true;
    }

    private void Place() // idk what a serialized field is but this works instead (the seniors called me boring)
    {
        float randomX = Random.Range(-4.5f, 4.5f);
        float randomY = Random.Range(-2f, 2f);
        
        Instantiate(GetRandomAd(), new Vector3(randomX, randomY, 10), Quaternion.identity);
    }

    private GameObject GetRandomAd()
    {
        int randomIndex = Random.Range(0, Ads.Count);
        return Ads[randomIndex];
    }
}
