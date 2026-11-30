using UnityEngine;

public class ComputerPaddle : MonoBehaviour
{
    public GameObject ball;
    void Start()
    {
        
    }

    void Update()
    {
        Vector3 ballPosition = ball.transform.position;
        Vector3 paddlePosition = transform.position;

        if (ballPosition.x > paddlePosition.x)
        {
            paddlePosition.y = ballPosition.y;
        }

        transform.position = paddlePosition;
    }
}
