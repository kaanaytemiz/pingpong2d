using UnityEngine;

public class GoalScript2 : MonoBehaviour
{




    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Ball"))
        {
            GameManager.Instance.p1Scored();
            GameManager.Instance.Goal();
        }
 
 
 
 
 
    }
}
