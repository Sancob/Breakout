using UnityEngine;

[CreateAssetMenu(fileName = "HighScore", menuName = "Tools/HighScore", order = 0)]
public class HighScore : PersistentScore
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int score = 0;
    public int hiScore = 10000;
}
