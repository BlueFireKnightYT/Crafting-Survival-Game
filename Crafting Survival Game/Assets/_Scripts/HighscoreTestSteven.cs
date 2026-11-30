using UnityEngine;
using System.Collections.Generic;

public class HighscoreTestSteven : MonoBehaviour
{
    private Dictionary<string, int> scores = new Dictionary<string, int>();

    void UpdateScore(string username, int points)
    {
        if (scores.ContainsKey(username))
        {
            if (scores[username] < points)
                scores[username] = points;
        }
        else
        {
            scores.Add(username, points);
        }
    }

    void Highscore()
    {
        int highestScore = 0;
        string bestUser = "unknown";
        
        foreach (var (user, score) in scores)
        {
            if (score > highestScore)
            {
                highestScore = score;
                bestUser = user;
            }
        }
        Debug.Log(bestUser + ", " + highestScore);
    }
}
