using UnityEngine;

public class Les5 : MonoBehaviour
{
    [SerializeField] Transform A;
    [SerializeField] Transform B;
    [SerializeField] Transform C;
    [SerializeField] Transform D;

    [SerializeField] pLine Line1;
    [SerializeField] pLine Line2;

    [SerializeField] Transform S;
    void Start()
    {
        
    }

    void Update()
    {
        Line1.SupportVector = A.position;
        Line1.DirectionVector = B.position - A.position;

        Line2.SupportVector = C.position;
        Line2.DirectionVector = D.position - C.position;
        S.position = Line1.IntersectionPoint(Line2);
    }

    
}
