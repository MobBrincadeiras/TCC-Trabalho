using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClothesBox : MonoBehaviour
{
    public float speed = 8f;
    public float destroyPositionX = 6.5f;
    private TapperLifeManager lifeManager;

    void Start()
    {
        lifeManager = FindObjectOfType<TapperLifeManager>();
    }

    void Update()
    {
        transform.position += Vector3.right * speed * Time.deltaTime;

        if (transform.position.x >= destroyPositionX)
        {
            lifeManager.LoseLife();
            Destroy(gameObject);
        }
    }
}
