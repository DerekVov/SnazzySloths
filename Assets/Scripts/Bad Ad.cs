using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BadAd : MonoBehaviour
{
    //need ad prefab to spawn ads when clicked
    
    public List<GameObject> Ads;
    //variable to spawn Count number of ads
    int count = 0;
    //Coroutine, starting the despawn timers
    public void Start()
    {
        StartCoroutine(CountdownUntilDeath());
    }
// Will despawn
    IEnumerator CountdownUntilDeath()
    {
        // give it five seconds to live
        yield return new WaitForSeconds(5f);
        Destroy(transform.parent.gameObject);
    }

    public void OnMouseDown()
    {
        //on click generate 5 ads
        while(count < 5){
            float randomX = Random.Range(-6.5f, 6.5f);
            float randomY = Random.Range(-2.75f, 2.75f);
            Instantiate(GetRandomAd(),new Vector3(randomX, randomY, 10), Quaternion.identity);
            count++;
        }
        // kills self
        Destroy(transform.parent.gameObject);
        count = 0;
    }

    public GameObject GetRandomAd()
    {
        int randomIndex = Random.Range(0, Ads.Count);
        return Ads[randomIndex];
    }
}
