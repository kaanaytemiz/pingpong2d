using UnityEngine;

public class GoalScript : MonoBehaviour
{
    


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Ball"))
        {
            GameManager.Instance.p2scored();
            GameManager.Instance.Goal();
        }
    }








}
