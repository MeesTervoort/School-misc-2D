using UnityEngine;

public class DeLes4 : MonoBehaviour
{
    [SerializeField] Transform sun;
    [SerializeField] Transform earth;
    [SerializeField] Transform venus;
    [SerializeField] Transform mercury;
    [SerializeField] Transform mars;
    [SerializeField] Transform moon;

    float angularVelocityEarth = 0.1f;
    float angleEarth = 0f;
    float REarth = 5.5f;

    float angularVelocityVenus = 0.15f;
    float angleVenus = 0f;
    float RVenus = 3.5f;

    float angularVelocityMercury = 0.2f;
    float angleMercury = 0f;
    float RMercury = 2f;

    float angularVelocityMars = 0.05f;
    float angleMars = 0f;
    float RMars = 6.5f;

    float angularVelocityMoon = 0.5f;
    float angleMoon = 0f;

    void Update()
    {
        earth.position = polarCoordinates(REarth, angleEarth);
        angleEarth += angularVelocityEarth * Time.deltaTime;

        venus.position = polarCoordinates(RVenus, angleVenus);
        angleVenus += angularVelocityVenus * Time.deltaTime;

        mercury.position = polarCoordinates(RMercury, angleMercury);
        angleMercury += angularVelocityMercury * Time.deltaTime;

        mars.position = polarCoordinates(RMars, angleMars);
        angleMars += angularVelocityMars * Time.deltaTime;

        moon.position = earth.position + polarCoordinates(0.5f, angleMoon);
        angleMoon += angularVelocityMoon * Time.deltaTime;
    }
    private Vector3 polarCoordinates(float R, float angle)
    {
        float x = R * Mathf.Cos(angle);
        float y = R * Mathf.Sin(angle);

        return new Vector3(x, y, 0f);
    }

    
}
