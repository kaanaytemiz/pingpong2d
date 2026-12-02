using UnityEngine;
using TMPro;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    [SerializeField] private BallMovement ball;
    [SerializeField] private PlayerController1 p1;
    [SerializeField] private PlayerController2 p2;
    [SerializeField] private TMP_Text p1Text;
    [SerializeField] private TMP_Text p2Text;

    private int p1score;
    private int p2score;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void Goal()
    {
        ball.ResetBall();
        p1.resetPos1();
        p2.resetPos2();
    }
    public void p1Scored()
    {
        p1score++;
        p1Text.text = p1score.ToString();
    }
    public void p2scored()
    {
        p2score++;
        p2Text.text = p2score.ToString();
    }
    public void QuitGame()
    {
        Application.Quit();
    }
    public void ResetScore()
    {
        p1score = 0;
        p2score = 0;
        p1Text.text = p1score.ToString();
        p2Text.text = p2score.ToString();
    }






}
