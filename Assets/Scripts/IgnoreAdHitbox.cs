using UnityEngine;

public class IgnoreAdHitbox : MonoBehaviour
{
    void Start()
    {
        GameObject[] viruses = GameObject.FindGameObjectsWithTag("Virus");

        Collider2D[] adColliders = GetComponentsInChildren<Collider2D>();

        foreach (GameObject virus in viruses)
        {
            Collider2D[] virusColliders = virus.GetComponentsInChildren<Collider2D>();

            foreach (Collider2D ad in adColliders)
            {
                foreach (Collider2D v in virusColliders)
                {
                    Physics2D.IgnoreCollision(ad, v, true);
                }
            }
        }
    }
}
