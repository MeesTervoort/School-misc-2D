using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class ScoreKeeper : MonoBehaviour
{
    public TextMeshPro PlayerPoint;
    public TextMeshPro ComputerPoint;
    int goalsPlayer;
    int goalsComputer;

    private void Awake()
    {
        goalsPlayer = 0;
        goalsComputer = 0;
        UpdateHUD();
    }
    public int GoalsPlayer {
        get {
            return goalsPlayer; 
        } 

        set {
            goalsPlayer = value;
            UpdateHUD();
        }
    }
    private void UpdateHUD()
    {
        PlayerPoint.text = goalsPlayer.ToString();
        ComputerPoint.text = goalsComputer.ToString();
    }


    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
