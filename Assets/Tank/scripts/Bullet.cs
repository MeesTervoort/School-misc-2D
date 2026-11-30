using Unity.VisualScripting;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public Vector3 Direction = Vector3.right;
    float speed = 10f;
    

    void Start()
    {
        Destroy(gameObject, 3.5f);
    }

    void Update()
    {
        transform.position += Direction * speed * Time.deltaTime;
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }

}
