using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    float moveSpeed = 0f;
    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        moveSpeed = 5f;
    }

    void Update()
    {
        transform.position += new Vector3(1f, 0f, 0f) * moveSpeed * Time.deltaTime;
    }
}