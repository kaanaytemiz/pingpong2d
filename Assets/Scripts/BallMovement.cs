using UnityEngine;

public class BallMovement : MonoBehaviour
{
    [SerializeField] private float speedIncrease = 2f;
    [SerializeField] private float speed = 5f;
    private Rigidbody2D rb;
    private Vector2 _direction;

    



    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        
    }
    private void Start()
    {
        float randomDirection = Random.Range(0, 2) == 0 ? -1f : 1f;
        _direction = new Vector2(randomDirection,0f);
        rb.linearVelocity = _direction * speed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            speed += speedIncrease;
            _direction.x = -_direction.x * 5f;
            float hitpoint = transform.position.y - collision.transform.position.y;
            _direction = new Vector2(_direction.x,hitpoint).normalized;
            rb.linearVelocity = _direction * speed;
        }
        if(collision.gameObject.CompareTag("Wall"))
        {
            _direction.y = -_direction.y;
            rb.linearVelocity = _direction * speed;
        }

    }
    public void ResetBall()
{
    transform.position = Vector2.zero;
    rb.linearVelocity = Vector2.zero;

    speedIncrease = 2f;
    speed = 30f;
    Start();
}
    
}
