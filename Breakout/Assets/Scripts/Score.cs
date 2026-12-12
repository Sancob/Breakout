using UnityEngine;
using TMPro;

public class Score : MonoBehaviour
{
    public TMP_Text textHiScore;
    public TMP_Text textScore;
    public Transform transformTextHiScore;
    public Transform transformTextScore;
    public HighScore highScoreSO;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transformTextHiScore = GameObject.Find("HighScore").transform;
        transformTextScore = GameObject.Find("Score").transform;
        textScore = transformTextScore.GetComponent<TMP_Text>();
        textHiScore = transformTextHiScore.GetComponent<TMP_Text>();
        /*if (PlayerPrefs.HasKey("HighScore"))
        {
            hiScore = PlayerPrefs.GetInt("HighScore");
        }*/
        highScoreSO.Cargar();
        textHiScore.text = $"High Score: {highScoreSO.hiScore}";
        highScoreSO.score = 0;
    }

    private void FixedUpdate()
    {
        highScoreSO.score += 50;
    }
    // Update is called once per frame
    void Update()
    {
        textScore.text = $"Score: {highScoreSO.score}";
        if (highScoreSO.score > highScoreSO.hiScore)
        {
            highScoreSO.hiScore = highScoreSO.score;
            textHiScore.text = $"High Score: {highScoreSO.hiScore}";
            highScoreSO.Guardar();
            //PlayerPrefs.SetInt("HighScore", hiScore);
        }
    }
}
