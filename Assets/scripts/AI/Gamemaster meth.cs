using UnityEngine;

public class Gamemastermeth : MonoBehaviour
{
    [SerializeField] private Transform A;
    [SerializeField] private Transform B;
    [SerializeField] private Transform Player;

    Vector3 differenceVector;
    float magnatude;
    Vector3 direction;
    float timer = 0;
    float speed = 1f;

    void Start()
    {
        differenceVector = B.position - A.position;
        magnatude = differenceVector.magnitude;
        direction = differenceVector / magnatude;
        Debug.Log("differenceVector: " + differenceVector);
        Debug.Log("magnatude: " + magnatude);
        Debug.Log("direction: " + direction);
        Player.position = A.position;
    }



    void Update()
    {
        Player.position += direction * speed * Time.deltaTime;
        timer += Time.deltaTime;

        float distanceTravelled = Vector3.Distance(A.position, Player.position);

        if (distanceTravelled >= magnatude)
        {
            Debug.Log("Time taken: " + timer + " seconds");

            timer = 0f;

            Transform temp = A;
            A = B;
            B = temp;
        }
    }
}
