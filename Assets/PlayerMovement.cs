using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    float moveSpeed = 0f;
    Rigidoby2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidoby2D<();
        moveSpeed = 5f;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3()
    }
}
