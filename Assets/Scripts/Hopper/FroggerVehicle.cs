using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FroggerVehicle : MonoBehaviour
{
    public float speed = 3f;
    public int direction = 1;

    public float destroyLimit = 12f;

    void Update()
    {
        transform.position += Vector3.right
            * direction
            * speed
            * Time.deltaTime;

        if (transform.position.x * direction > destroyLimit)
        {
            Destroy(gameObject);
        }
    }

}
