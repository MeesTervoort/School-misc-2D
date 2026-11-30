using UnityEditor.Experimental.GraphView;
using TMPro;
using UnityEngine;

public class Ball : MonoBehaviour
{
    Vector3 velocity = new Vector3(1,3,0);
    Vector3 direction;
    public float speed = 15;
    int scorePlayer = 0;
    int scoreAI = 0;

    [SerializeField] TextMeshProUGUI scoreTextLeft;
    [SerializeField] TextMeshProUGUI scoreTextRight;

    void Start()
    {
        direction = velocity.normalized;
        scoreTextLeft.text = "0";
        scoreTextRight.text = "0";
    }

    void Update()
    {
        velocity = direction.normalized * speed;
        transform.position += velocity * Time.deltaTime;

        if (transform.position.x < -10)
        {
            transform.position = Vector3.zero;
            scorePlayer++;
            scoreTextLeft.text = scorePlayer.ToString();
        }
        if (transform.position.y < -10)
        {
            transform.position = Vector3.zero;
            scoreAI++;
            scoreTextRight.text = scoreAI.ToString();
        }
        if (transform.position.x < -10 || transform.position.x > 11)
        {
            transform.position = Vector3.zero;
            scoreAI++;
            scoreTextRight.text = scoreAI.ToString();

            if (scoreAI >= 10)
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene("DJ pong"); 
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
            {
                direction.y = -direction.y;
            }
        else if (collision.gameObject.CompareTag("Player"))
            {
                direction.x = -direction.x;
            }
    }
}
