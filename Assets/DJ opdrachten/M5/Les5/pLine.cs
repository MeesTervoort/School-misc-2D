using UnityEngine;
using static Unity.Cinemachine.IInputAxisOwner.AxisDescriptor;

public class pLine : MonoBehaviour
{
    [SerializeField] LineRenderer lineRenderer;

    public Vector3 SupportVector = new Vector3(0, 0, 0);
    public Vector3 DirectionVector = new Vector3(1, 2, 0);
    public float parameter;

    public Color Linecolor;

    private void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.startColor = Linecolor;
        lineRenderer.endColor = Linecolor;
    }
    void Update()
    {
        DirectionVector.Normalize();
        lineRenderer.SetPosition(0, SupportVector - 20 * DirectionVector);
        lineRenderer.SetPosition(1, SupportVector + 20 * DirectionVector);
    }
    public Vector3 IntersectionPoint(pLine otherLine)
    {
        Matrix2x2 matrix = new Matrix2x2(DirectionVector.x, -otherLine.DirectionVector.x, DirectionVector.y, -otherLine.DirectionVector.y);
        float determinant = matrix.Determinant();

        if (determinant == 0)
        {
            Debug.Log("Lines are parallel, no intersection.");
            return Vector3.zero; 
        }

        float a = otherLine.SupportVector.x - SupportVector.x;
        float b = otherLine.SupportVector.y - SupportVector.y;

        float c = -otherLine.DirectionVector.x;
        float d = -otherLine.DirectionVector.y;

        Matrix2x2 matrix2x2 = new Matrix2x2(a, c, b, d);
        float t1 = matrix2x2.Determinant() / determinant;

        Vector3 intersection = SupportVector + t1 * DirectionVector;
        return intersection;
    }

    public void SetColor(Color color)
    {
        Linecolor = color;
    }
}

        