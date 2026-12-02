using UnityEngine;

public class PlayerController2 : MonoBehaviour
{
    [SerializeField] Rigidbody2D rb;
    [SerializeField] float speed = 2f;
    [SerializeField] KeyCode downKey;
    [SerializeField] KeyCode upKey;
    private Vector3 startPos2;
    float movement;
    [SerializeField] private Transform playerBody2;

   
    private void Awake()
    {
        rb = GetComponentInChildren<Rigidbody2D>();
        startPos2 = playerBody2.position;
    }

    private void Update()
    {
        movement = 0f;
        if(Input.GetKey(upKey))
        {
            movement =1f;
        }
        if(Input.GetKey(downKey))
        {
            movement = -1f;
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(0f, movement * speed);
    }

    public void resetPos2()
    {
        playerBody2.position = startPos2;
    }



}
