using UnityEngine;

public class Flash : MonoBehaviour
{
    public Color flashColor = Color.red;
    public float flashTime = 0.1f;

    SpriteRenderer sprite;
    Color normalColor;
    float timer = 0f;

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        normalColor = sprite.color;
    }

    void Update()
    {
        if (timer > 0f)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                sprite.color = normalColor;
            }
        }
    }

    public void Bang()
    {
        sprite.color = flashColor;
        timer = flashTime;
    }
}