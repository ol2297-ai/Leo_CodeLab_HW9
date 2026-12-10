using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class UI : MonoBehaviour
{
    public Image BAR;
    public float timer;
    public float MaxTime;
    public float score;
    public TMP_Text scoretext;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = MaxTime;
    }

    // Update is called once per frame
    void Update()
    {
        scoretext.text = score.ToString();
        timer = timer - Time.deltaTime;
        BAR.fillAmount = timer / MaxTime;
        if (timer <=0)
        {
            GameData.FinalScore = score;
            SceneManager.LoadScene(2);
        }
    }
}
