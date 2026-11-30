using UnityEngine;

public class DeLes3 : MonoBehaviour
{
    [SerializeField] Transform rocket;

    Vector3 velocity;
    Vector3 acceleration;

    [SerializeField] GVector[] vectors;
    void Start()
    {
        velocity = new Vector3(2, 0, 0);
    }

    void Update()
    {
        float distance = Vector3.Distance(rocket.position, Vector3.zero);
        acceleration = -2 * rocket.position / (distance * distance);

        rocket.transform.right = velocity;

        velocity += acceleration * Time.deltaTime;
        rocket.position += velocity * Time.deltaTime;

        vectors[0].transform.position = rocket.position;
        vectors[1].transform.position = rocket.position;

        vectors[0].vector = velocity;
        vectors[1].vector = acceleration;

    }
}
