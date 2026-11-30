using UnityEngine;

public class Les2 : MonoBehaviour
{
    [SerializeField] Transform[] points;
    [SerializeField] GameObject ball;
    [SerializeField] pLine line;
    [SerializeField] GVector[] vectors;
    Matrix3x3 matrix;

    Vector3 velocity = new Vector3(4, 3, 0);
    Vector3 normal, tangent;

    Vector2 minScreen, maxScreen;

    SpriteRenderer BallRenderer;
    void Start()
    {
        minScreen = Camera.main.ScreenToWorldPoint(Vector2.zero);
        maxScreen = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width,Screen.height));
        BallRenderer = ball.GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        ball.transform.position += velocity * Time.deltaTime;

        if (ball.transform.position.x > maxScreen.x || ball.transform.position.x < minScreen.x  )
        {
            velocity.x *= -1;
        }
        if (ball.transform.position.y > maxScreen.y || ball.transform.position.y < minScreen.y)
        {
            velocity.y *= -1;
        }

        line.SupportVector = points[0].position;
        line.DirectionVector = points[1].position - points[0].position;

        matrix = new Matrix3x3(points[0].position.x, points[1].position.x, ball.transform.position.x,
            points[0].position.y, points[1].position.y, ball.transform.position.y, 1, 1, 1);

        if (matrix.Determinant() > 0)
        {
            BallRenderer.color = Color.purple;
        }
        else if (matrix.Determinant() < 0)
        {
            BallRenderer.color = Color.pink;
        }
        else
        {
            BallRenderer.color = Color.red;
        }

        vectors[0].transform.position = ball.transform.position;
        vectors[0].vector = velocity *0.3f;

        vectors[1].transform.position = ball.transform.position;
        vectors[2].transform.position = ball.transform.position;

        tangent = line.DirectionVector.normalized;
        normal = new Vector3(-tangent.y, tangent.x, 0);

        normal *= Vector3.Dot(velocity, normal);
        tangent *= Vector3.Dot(velocity, tangent);


        vectors[1].vector = normal * 0.3f;
        vectors[2].vector = tangent * 0.3f;

        if (matrix.Determinant() < 0)
        {
            velocity = tangent - normal;
        }

    }
}
