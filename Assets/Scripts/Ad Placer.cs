using System.Collections;
using UnityEngine;

public class AdPlacer : MonoBehaviour
{
    // need ad prefab to generate ads
    public GameObject AdPrefab;
    private bool isOkToCreate = true;
    
    // HELP I HAD SOME SENIORS TRY TO HELP SPAWN ADS IN BOUNDS IDK WHAT THIS IS
    [SerializeField] private GameObject adArea; 
    //JON PLEASE DON'T MAKE ME EXPLAIN WHAT A SERIALIZED FIELD IS I TRULY DON'T KNOW
    
    void Update()
    {
        if (isOkToCreate) // is creation ok? then start spawning
        {
            StartCoroutine(CountDownUntilCreation());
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
        float randomX = Random.Range(-6.5f, 6.5f);
        float randomY = Random.Range(-3.5f, 3.5f);
        Instantiate(AdPrefab, new Vector3(randomX, randomY, 10), Quaternion.identity);
    }
}
