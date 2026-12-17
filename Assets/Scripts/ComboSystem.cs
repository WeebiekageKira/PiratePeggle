using System;
using System.Collections.Generic;
using UnityEngine;

public class ComboSystem : MonoBehaviour
{

    public static event Action<int, int> OnScoreChange;

    private List<string> bumperTags = new List<string>();
    [SerializeField] private int scoreMultiplier = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        BumperHit.onBumperHit += CheckForCombo;
    }

    private void OnDisable()
    {
        BumperHit.onBumperHit -= CheckForCombo;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void CheckForCombo(string tag, int bumperValue)
    {
        Debug.Log("Bumper geraakt met tag: " + tag + "En score: " + bumperValue);
        bumperTags.Add(tag);

        if (bumperTags.Count > 1)
        {
            //check of de op 1 na laatste tag gelijk is aan de laatste
            if (bumperTags[bumperTags.Count - 2] == bumperTags[bumperTags.Count - 1])
            {
                //Zo ja? Combo Chain is nog heel
                scoreMultiplier++;
                Debug.Log("Combo chain heel");
                
            }
            else
            {
                //Zo nee? Combo Chain is verbroken
                scoreMultiplier = 1;
                bumperTags.Clear();
                Debug.Log("Combo chain verbroken");
            }
        }


        ScoreManager.Instance.AddScore(bumperValue * scoreMultiplier);
        OnScoreChange?.Invoke(ScoreManager.Instance.score, scoreMultiplier); //stuurt info naar uiscoreboard
        Debug.Log($"Score: {ScoreManager.Instance.score} || Multiplier: {scoreMultiplier}X");
    }
}
