
using UnityEngine;

public class Ads : MonoBehaviour
{
    // Click on the ad, it destroys itself
    // IDK if still needed now using the new input system on Click Priority
      void OnMouseDown()
      {
         Destroy(transform.parent.gameObject);
      }
}
