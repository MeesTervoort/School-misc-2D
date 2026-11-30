using UnityEngine;

public class Les4 : MonoBehaviour
{
    [SerializeField] Transform Ball;
    Vector3 velocity = new Vector3(2, 3, 0);

    public Matrix2x2 ReflectInXAxis;
    [SerializeField] GVector vector;

    Vector2 minScreen, maxScreen;
    void Start()
    {
        ReflectInXAxis = new Matrix2x2(1, 0, 0, -1);
        minScreen = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0));
        maxScreen = Camera.main.ViewportToWorldPoint(new Vector3(1, 1, 0));
    }

    void Update()
    {
        transform.position += velocity * Time.deltaTime;

        vector.vector = velocity;
        //vector.transform.position = Ball.position;

        if (Ball.position.y > maxScreen.y || Ball.position.y < minScreen.y)
        {
            velocity = ReflectInXAxis.Multiply(velocity);

        }
        if (Ball.position.x > maxScreen.x || Ball.position.x < minScreen.x)
        {
            velocity.x = -velocity.x;
        }
    }
}