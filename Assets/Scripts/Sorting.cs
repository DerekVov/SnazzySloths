using UnityEngine;
//This program stops weird overlap with layering making overlapping ads not merge with each other
public class Sorting : MonoBehaviour
{
    private static int nextSortingOrder = 0;

    void Awake() // does this IMMEDIATELY
    {
        SpriteRenderer[] renderers = GetComponentsInChildren<SpriteRenderer>(); //Gets the sprite

        foreach (SpriteRenderer sr in renderers)
        {
            if (sr.gameObject.name == "Close") // Checks object name, gives it +1 layer over the other thing
            {
                sr.sortingOrder = nextSortingOrder + 1;
            }
            else
            {
                sr.sortingOrder = nextSortingOrder; //the parent body is generated behind the close button
            }
        }

        nextSortingOrder += 2;// next ad will get larger layer
    }
}
