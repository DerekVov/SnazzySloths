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
                if (hit.CompareTag("AdClose") && !IsCovered(hit, mouseClick))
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
            
            // 3rd priority: Virus minions take precedent over main virus
            foreach (Collider2D hit in mouseClick)
            {
                VirusMinion m = hit.GetComponent<VirusMinion>();
                if (m != null)
                {
                    m.OnClicked();
                    return;
                }
            }

            // 4th priority: Main virus receives click and takes damage
            foreach (Collider2D hit in mouseClick)
            {
                if (hit.CompareTag("Virus"))
                {
                    Virus v = hit.GetComponent<Virus>(); // NEW VIRUS DAMAGE CODE
                    v.OnClicked();

                }
            }
        }
    }
    
    bool IsCovered(Collider2D close, Collider2D[] hits) // DETERMINES IF AN AD IS COVERED BY ANOTHER AD
    {
        int closeOrder = close.GetComponent<SpriteRenderer>().sortingOrder;

        foreach (Collider2D other in hits)
        {
            if (other.CompareTag("Blocker"))
            {
                int otherOrder = other.GetComponent<SpriteRenderer>().sortingOrder;

                if (otherOrder > closeOrder)
                {
                    return true;
                }
            }
        }

        return false;
    }
}
