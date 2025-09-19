using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AppleTree : MonoBehaviour
{
    [Header("Inscribed")]
    // Prefab for instantiating apples
    public GameObject applePrefab;

    // Speed at which the AppleTree moves
    public float speed = 1f;

    // Distance where AppleTree turns around
    public float leftAndRightEdge = 10f;

    // Chance that the AppleTree will change directions
    public float changeDirChance = 0.02f;

    // Seconds between Apples instantiations
    public float appleDropDelay = 1f;

    void Start()
    {
        // Start dropping apples after 2 seconds
        Invoke("DropApple", 2f);   // 29.6a
    }

    void DropApple()               // 29.6b
    {
        GameObject apple = Instantiate<GameObject>(applePrefab); // 29.6c
        apple.transform.position = transform.position;           // 29.6d

        // Call this method again after appleDropDelay
        Invoke("DropApple", appleDropDelay);                     // 29.6e
    }

    void Update()
    {
        // Basic Movement
        Vector3 pos = transform.position;
        pos.x += speed * Time.deltaTime;
        transform.position = pos;

        // Changing Direction (bounce at edges)
        if (pos.x < -leftAndRightEdge)
        {
            speed = Mathf.Abs(speed);  // Move right
        }
        else if (pos.x > leftAndRightEdge)
        {
            speed = -Mathf.Abs(speed); // Move left
        }
    }

    void FixedUpdate()
    {
        // Random direction changes (time-based)
        if (Random.value < changeDirChance)
        {
            speed *= -1;
        }
    }
}
