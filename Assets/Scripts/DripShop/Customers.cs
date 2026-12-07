using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Customers : MonoBehaviour
{
    public float speed = 1.5f;
    public float limitPositionX = -5.8f;

    public float returnSpeed = 4f;
    public float exitPositionX = 6.5f;

    private bool isServed = false;
    private TapperScoreManager scoreManager;
    private TapperLifeManager lifeManager;

    public Sprite seriousSprite;
    public Sprite happySprite;

    private SpriteRenderer spriteRenderer;

    public int points = 10;

    void Start()
    {
        scoreManager = FindObjectOfType<TapperScoreManager>();
        lifeManager = FindObjectOfType<TapperLifeManager>();

        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = seriousSprite;
        spriteRenderer.color = Color.white;
    }

    void Update()
    {
        if (!isServed)
        {
            transform.position +=
                Vector3.left * speed * Time.deltaTime;

            if (transform.position.x <= limitPositionX)
            {
                lifeManager.LoseLife();
                Destroy(gameObject);
            }
        }
        else
        {
            transform.position +=
                Vector3.right * returnSpeed * Time.deltaTime;

            if (transform.position.x >= exitPositionX)
            {
                Destroy(gameObject);
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isServed)
            return;

        ClothesBox box = other.GetComponent<ClothesBox>();

        if (box != null)
        {
            isServed = true;
            scoreManager.AddPoints(points);

            GetComponent<Collider2D>().enabled = false;

            spriteRenderer.sprite = happySprite;
            spriteRenderer.flipX = !spriteRenderer.flipX;

            other.enabled = false;
            Destroy(other.gameObject);
        }
    }
}
