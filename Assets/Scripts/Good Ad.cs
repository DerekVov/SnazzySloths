using UnityEngine;
using System.Collections;

public class GoodAd : MonoBehaviour
{
    //initial radius, can modify if too weak or OP
    public float destroyRadius = 3f;
    // Starts Coroutine
    public void Start()
    {
        StartCoroutine(CountdownUntilDeath());
    }
    // this one will also have a lifetime
    IEnumerator CountdownUntilDeath()
    {
        yield return new WaitForSeconds(5f);
        Destroy(transform.parent.gameObject);
    }

   public void OnMouseDown()
    {
        // Find all colliders within the radius
        Collider2D[] nearbyObjects = Physics2D.OverlapCircleAll(transform.parent.position, destroyRadius);
        
        foreach (Collider2D nearby in nearbyObjects)
        {
            // Won't destroy anything but stuff labeled ads
            if (nearby.transform.parent != null && nearby.transform.parent.CompareTag("Ad"))
            {
                Destroy(nearby.transform.parent.gameObject); // destroys ads nearby
            }
        }
    }
}
