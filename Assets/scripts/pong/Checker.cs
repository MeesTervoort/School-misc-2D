using UnityEngine;

public class Checker : MonoBehaviour
{
    public int goalsPlayer;
    public int goalsComputer;
    void Start()
    {
        
    }

    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.tag == "Ball")
        {
            goalsPlayer++;
            Debug.Log(goalsPlayer);
        }
    }
}
