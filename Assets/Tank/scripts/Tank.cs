using UnityEngine;

public class Tank : MonoBehaviour
{
    [SerializeField] Bullet PrefabBullet;
    float horizontal;
    float vertical;

    void Start()
    {
        
    }

    void Update()
    {
        horizontal = Input.GetAxis("Horizontal");
        vertical = Input.GetAxis("Vertical");   

        transform.Translate(Vector3.right * vertical * Time.deltaTime * 5);
        transform.Rotate(Vector3.forward * horizontal * Time.deltaTime * 100);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Bullet InstanceOfBullet = Instantiate(PrefabBullet, transform.position, transform.rotation);
            InstanceOfBullet.Direction = transform.right;
        }

    }
}
