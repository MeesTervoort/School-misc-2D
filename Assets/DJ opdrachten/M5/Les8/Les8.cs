using UnityEngine;

public class Les8 : MonoBehaviour
{
    [SerializeField] Transform[] Points;
    [SerializeField] pLine[] Lines;
    [SerializeField] GVector[] vectors;
    void Start()
    {
        Lines[0].SetColor(Color.red);
        Lines[1].SetColor(Color.blue);
    }

    void Update()
    {
        vectors[0].transform.position = Points[0].position;
        vectors[0].vector = Points[1].position - Points[0].position;

        Lines[0].SupportVector = Points[0].position;
        Lines[0].DirectionVector = (Points[2].position - Points[0].position).normalized;

        Lines[1].SupportVector = Points[0].position;
        Lines[1].DirectionVector = new Vector3(-Lines[0].DirectionVector.y, Lines[0].DirectionVector.x, 0);

        vectors[1].transform.position = Points[0].position;
        vectors[2].transform.position = Points[0].position;

        vectors[1].vector = Lines[0].DirectionVector;
        vectors[2].vector = Lines[1].DirectionVector;

        vectors[1].vector = vectors[1].vector * Vector3.Dot(vectors[0].vector, vectors[1].vector);
        vectors[2].vector = vectors[2].vector * Vector3.Dot(vectors[0].vector, vectors[2].vector);
    }

    
}
