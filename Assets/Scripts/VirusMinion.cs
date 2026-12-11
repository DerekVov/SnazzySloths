using UnityEngine;

public class VirusMinion : MonoBehaviour
{
    public int maxHp = 5;
    public float orbitSpeed = 90f; // MINIONS ORBIT THE PLAYER
    int hp;

    Virus parent; // TRACKS THE PARENT SO THAT THE AMOUNT OF MINIONS LEFT IS KNOWN BY THE PARENT
    float radius; // RADIUS OF THE ORBIT
    float angle; // LOCATION ON THE ORBIT
    
    void Start()
    {
        hp = maxHp;
    }
    
    public void Setup(Virus virus, float startAngle, float orbitRadius) // SETS STARTING VALUES FOR MINION
    {
        parent = virus;
        angle = startAngle;
        radius = orbitRadius;
        PlaceOnPath();
    }
    
    void Update()
    {
        if (parent == null) return; // PREVENTS MINION FROM ORBITING NOTHING. TESTING PURPOSES

        angle += orbitSpeed * Time.deltaTime; // MOVES ALONG ORBIT
        PlaceOnPath();
    }
    
    void PlaceOnPath() // PLACES THE MINION IN ORBIT
    {
        float rad = angle * Mathf.Deg2Rad;
        float currentRadius = radius + Mathf.Sin(Time.time * 2f) * 0.8f; // MAKES ORBIT EXPAND AND CONTRACT VIA SIN CURVE
        Vector3 offset = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f) * currentRadius; // USES EVERYTHING TO DETERMINE CURRENT POSITION
        transform.position = parent.transform.position + offset; // PLACES MINION ON ANGLE OFFSET
    }



    public void OnClicked()
    {
        hp -= 1;
        GetComponent<Flash>().Bang();

        if (hp <= 0)
        {
            if (parent != null)
            {
                parent.MyBabies(); // TELLS VIRUS THIS MINION IS DEAD
            }
            Destroy(gameObject);
        }
    }
}