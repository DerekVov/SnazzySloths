using UnityEngine;
using UnityEngine.InputSystem;

public class ClickPriority : MonoBehaviour
{
    void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            //Tracks the Mouse
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(
                Mouse.current.position.ReadValue()
            );
            //GIVES THE MOUSE A HITBOX
            Collider2D[] mouseClick = Physics2D.OverlapPointAll(mousePosition);
            // CHECKS IF MOUSE AND CLOSE BUTTON COLLIDE ON CLICK
            foreach (Collider2D hit in mouseClick)
            {
                if (hit.CompareTag("AdClose"))
                {
                    GoodAd goodAd = hit.GetComponentInParent<GoodAd>();
                    BadAd badAd = hit.GetComponentInParent<BadAd>();
                    Ads normalAd = hit.GetComponentInParent<Ads>();

                    if (goodAd != null)
                    {
                        goodAd.OnMouseDown();
                    }
                    else if (badAd != null)
                    {
                        badAd.OnMouseDown();
                    }
                    else if (normalAd != null)
                    {
                        normalAd.OnMouseDown();
                    }

                    return;

                }
            }
            //2nd priority: the body of the ad blocks anything over it
            foreach (Collider2D hit in mouseClick)
            {
                if (hit.CompareTag("Blocker"))
                {
                    return;
                }
            }

            // Third priority: Virus receives click and takes damage
            foreach (Collider2D hit in mouseClick)
            {
                if (hit.CompareTag("Virus"))
                {
                    hit.transform.localScale *= 0.99f;

                }
            }
        }
    }
}
