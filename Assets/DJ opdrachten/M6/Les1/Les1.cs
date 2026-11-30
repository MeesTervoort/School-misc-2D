using UnityEngine;

public class Les1 : MonoBehaviour
{
    [SerializeField] private Transform[] points;
    //[SerializeField] private float speed = 5f;
    [SerializeField] private MeshFilter meshFilter;
    [SerializeField] private MeshRenderer meshRenderer;
    Mesh mesh;
    Matrix3x3 matrix;

    void Start()
    {
        mesh = new Mesh();

    }

    void Update()
    {
        matrix = new Matrix3x3(points[0].position.x, points[1].position.x, points[2].position.x,
        points[0].position.y, points[1].position.y, points[2].position.y,
        1, 1, 1);

        mesh.vertices = new Vector3[] { points[0].position, points[1].position, points[2].position };
        mesh.triangles = new int[] { 0, 1, 2 };
        mesh.RecalculateNormals();
        meshFilter.mesh = mesh;


        if (matrix.Determinant() > 0)
            meshRenderer.material.color = Color.pink;
        else if (matrix.Determinant() < 0)
            meshRenderer.material.color = Color.purple;
        else
            

        Debug.Log("Determinant: " + matrix.Determinant());
    }
}




        //mesh.vertices = new Vector3[] { points[0].position, points[1].position, points[2].position };
        //mesh.triangles = new int[] { 0, 1, 2 };
        //mesh.RecalculateNormals();
        //meshFilter.mesh = mesh;

