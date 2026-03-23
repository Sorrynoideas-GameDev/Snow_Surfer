using UnityEngine;
using TMPro;
using UnityEngine.SocialPlatforms.Impl;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoretext;
    int score = 0;

    public void AddScore(int AdditionalScore)
    {
        score += AdditionalScore;
        scoretext.text = "Score :" + score;
    }
}
