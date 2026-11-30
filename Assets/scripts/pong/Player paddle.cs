using UnityEngine;

public class PlayerPaddle : MonoBehaviour
{
    [SerializeField] Rigidbody2D rg;
    public float speed = 10f;

    void Update()
    {
        MoveGameObject();
    }

    private void MoveGameObject()
    {
        float verticalInput = Input.GetAxis("Vertical");

        rg.linearVelocity = new Vector2(0, verticalInput * speed);
    }
}

