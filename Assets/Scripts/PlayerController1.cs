using UnityEngine;

public class PlayerController1 : MonoBehaviour
{
    [SerializeField] Rigidbody2D rb;
    [SerializeField] BoxCollider2D col;
    [SerializeField] float speed = 2f;
    private float movement;
    private Vector3 startPos1;
    [SerializeField] private Transform playerBody1;

    
    private void Awake()
    {
        rb = GetComponentInChildren<Rigidbody2D>();
        col = GetComponentInChildren<BoxCollider2D>();
        startPos1 = playerBody1.position;
    }
    private void Update()
    {
        movement = Input.GetAxisRaw("Vertical");
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(0f,movement * speed);
    }

    public void resetPos1()
    {
        playerBody1.position = startPos1;
    }



}
