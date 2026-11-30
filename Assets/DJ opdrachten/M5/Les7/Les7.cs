using UnityEngine;
using UnityEngine.UIElements;

public class Les7 : MonoBehaviour
{
    [SerializeField] Transform A;
    [SerializeField] GVector[] GVectors;

    float angle;
    float magnitude;

    void Start()
    {
        GVectors[1].vector = new Vector3(1, 0, 1);
        GVectors[2].vector = new Vector3(0, 1, 0);
    }

    void Update()
    {
        GVectors[0].vector = A.position;

        angle = Mathf.Atan2(GVectors[0].vector.y, GVectors[0].vector.x);
        magnitude = GVectors[0].vector.magnitude;

        GVectors[1].vector = new Vector3(magnitude * Mathf.Cos(angle), 0, 0);
        GVectors[2].vector = new Vector3(0, magnitude * Mathf.Sin(angle), 0);

    }
}
