
using UnityEngine;

public class Ads : MonoBehaviour
{
    // Click on the ad, it destroys itself
    // IDK if still needed now using the new input system on Click Priority
      public void OnMouseDown()
      {
         Destroy(transform.parent.gameObject);
      }
}
