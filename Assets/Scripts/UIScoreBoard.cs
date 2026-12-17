using UnityEngine;
using TMPro;

public class UIScoreBoard : MonoBehaviour
{
    public TMP_Text scoreField;
    public TMP_Text multiplierField;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ComboSystem.OnScoreChange += UpdateUI;
    }
    private void OnDisable()
    {
        ComboSystem.OnScoreChange -= UpdateUI;          //Stop met luisteren
    }


    // Update is called once per frame
    void Update()
    {

    }

    private void UpdateUI(int score, int multiplier)    //ontvang de score en de multiplier uit het bericht
    {
        scoreField.text = "Score: " + score;
        multiplierField.text = "Multiplier: " + multiplier;

    }
}