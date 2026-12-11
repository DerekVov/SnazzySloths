using UnityEngine;

public class Virus : MonoBehaviour
{
    public float maxHp = 80f;
    public float speed = 5f;
    public GameObject minionPrefab;
    public GameObject encryptOverlay;
    public int minionCount = 3; // NUMBER OF MINIONS THAT SPAWN ON PHASE 2 START (was feeling cute)
    public float orbitRadius = 2f; // SIZE OF MINION ORBIT
    
    // PHASE 3 MOVEMENT CODE
    public float maxSpeed = 10f;
    public float acceleration = 12f; 
    public float slowDistance = 3f; // DISTANCE FROM POINT WHERE DECELERATION STARTS
    
    // DEATH CODE
    public float spinSpeed = 360f;
    public float deathTime = 5f; // SECONDS FROM HP REACHING ZERO TO DEATH
    float deathTimer;
    
    // EXPLOSION CODE
    public float explosionTime = 1f; // LENGTH OF EXPLOSION
    float explosionTimer;

    public GameObject[] normalAds;
    public GameObject goodAd;
    public GameObject badAd;
    //Show UI
    public UI Ui;
    
    // 0 = inactive, 1-3 = working, 4 = dead, 5 = exploding
    // 1 activates on start, 2 activates at 50%, 3 activates once minions are killed, 4 actives when hp = 0, 5 activates like 5 sec later idk
    int phase = 0;
    float hp;
    float startScale;
    Rigidbody2D body;
    Vector2 lastVelocity; // SAVES VELOCITY, USED FOR WALL BOUNCING
    int minionsAlive; // FOR DETERMINING WHEN PHASE 2 ENDS
    Vector2 target; // FOR PHASE 2-3, WHERE VIRUS HEADS TO
    
    void Start()
    {
        hp = maxHp;
        startScale = transform.localScale.x;
        body = GetComponent<Rigidbody2D>();
    }
    
    void Update()
    {
        encryptOverlay.SetActive(phase == 2); // Makes the encrypt overlay show if phase 2
        
        if (phase == 0 && Game.IsGameRunning())
        {
            phase = 1;
            Vector2 dir = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f));
            body.linearVelocity = dir.normalized * speed;
        }
        
        if (phase == 2)
        {
            Vector2 toTarget = target - (Vector2)transform.position;

            if (toTarget.magnitude < 0.3f) // MAGNITUDE = DISTANCE TO POINT IN STRAIGHT LINE
            {
                PickPoint();
            }
            else
            {
                body.linearVelocity = toTarget.normalized * speed; // FIXED SPEED, NO ACCELERATION YET
            }
        }
        
        if (phase == 3 || phase == 4)
        {
            Vector2 toTarget = target - (Vector2)transform.position;

            if (toTarget.magnitude < 0.3f)
            {
                PickPoint();
            }
            else
            {
                Vector2 wantedVelocity = toTarget.normalized * maxSpeed;
                body.linearVelocity = Vector2.MoveTowards(body.linearVelocity, wantedVelocity, acceleration * Time.deltaTime); // EASES INTO THE NEW DIRECTION
            }
        }
        
        if (phase == 4) 
        {
            transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime); // MAKES VIRUS SPIN OUT
            deathTimer -= Time.deltaTime; // COUNTDOWN

            if (deathTimer <= 0f)
            {
                Explodes(); // AAAAAAAAA
            }
        }
        
        if (phase == 5)
        {
            explosionTimer -= Time.deltaTime;

            if (explosionTimer <= 0f)
            {
                Destroy(gameObject); // NOW IT GOES AWAY.
            }
        }
    }
    
    void FixedUpdate()
    {
        // UPDATES SAVED VELOCITY
        lastVelocity = body.linearVelocity;
    }
    
    void OnCollisionEnter2D(Collision2D c)
    {
        if (phase != 1) return; // ONLY BOUNCE IF PHASE 1
        if (c.gameObject.layer != gameObject.layer) return; // ONLY BOUNCE OFF WALLS // ONLY BOUNCE OFF WALLS

        Vector2 v = Vector2.Reflect(lastVelocity, c.contacts[0].normal); // USES THE SAVED VELOCITY TO ACCURATELY GET BOUNCE VELOCITY
        v.x += Random.Range(-1f, 1f) * speed;
        v.y += Random.Range(-1f, 1f) * speed;
        body.linearVelocity = v.normalized * speed;
    }
    
    void StartPhase2()
    {
        phase = 2;
        PickPoint(); // BEGINS NEW MOVEMENT AI, PICKS POINT TO GO TO
        minionsAlive = minionCount;

        for (int i = 0; i < minionCount; i++)
        {
            float startAngle = i * (360f / minionCount); // SPACES MINIONS EVENLY ALONG ORBIT
            GameObject minion = Instantiate(minionPrefab);
            minion.GetComponent<VirusMinion>().Setup(this, startAngle, orbitRadius);
        }
    }

    public void MyBabies()
    {
        minionsAlive -= 1;

        if (minionsAlive <= 0)
        {
            phase = 3; // ALL MINIONS DEAD, PHASE 3 BEGINS
        }
    }
    
    void Dies()
    {
        phase = 4; 
        GetComponent<SpriteRenderer>().sortingOrder = 10000; // explosions are cool
        deathTimer = deathTime; // Begins timer
        acceleration *= 3f; // INCREASES ACCEL + SPEED FOR MAXIMUM DEATH
        maxSpeed *= 3f;
        GetComponent<Animator>().Play("BUDDYDEATH"); // SWITCHES TO DEATH ANIMATION
    }
    
    void Explodes()
    {
        phase = 5;
        explosionTimer = explosionTime; // SETS EXPLOSION TIMER
        body.linearVelocity = Vector2.zero; // FREEZES
        body.angularVelocity = 0f; // STOPS ANY REMAINING SPIN
        transform.rotation = Quaternion.identity; // STRAIGHTENS THE SPRITE
        GetComponent<Animator>().Play("BOOM"); // explodes.
        
    }
    
    void SpawnAd()
    {
        int roll = Random.Range(0, 10); // 0 TO 9
        GameObject ad = normalAds[Random.Range(0, normalAds.Length)]; // 60% REGULAR
        if (roll >= 8)
        {
            ad = badAd; // 20% BAD
        }
        else if (roll >= 6)
        {
            ad = goodAd; // 20% GOOD
        }

        Instantiate(ad, new Vector3(Random.Range(-4f, 4f), Random.Range(-2f, 2f), 10), Quaternion.identity);
    }
    
    void PickPoint()
    {
        float x = Random.Range(-7.5f, 7.5f); 
        float y = Random.Range(-4f, 4f);
        target = new Vector2(x, y);
    }
    
    public void OnClicked()
    {
        if (phase == 0 || phase == 2 || phase >= 4) return; // IMMUNE AT TILE SCREEN, PHASE 2 AND WHILE DYING
        hp -= 1f;
        GetComponent<Flash>().Bang();
        transform.localScale = Vector3.one * startScale * (1f - ((1f - hp / maxHp) * (1f / 2f))); // SHRINKS
        if (hp <= 0f)
        {
            Dies();
            return;
        }
    
        if (phase == 1)
        {
            speed += 0.05f;
            body.linearVelocity = body.linearVelocity.normalized * speed;
            
            if ((maxHp - hp) % 4 == 0) // EVERY 4TH HIT SPAWNS AN AD
            {
                SpawnAd();
            }
            
            if (hp <= maxHp / 2f) // AT 50% HP
            {
                StartPhase2();
            }
        }
        
        if (phase == 3)
        {
            if ((maxHp - hp) % 8 == 0) // EVERY 8TH HIT SPAWNS AN AD
            {
                SpawnAd();
            }
        }

    }
}