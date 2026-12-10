using TMPro;
using UnityEngine;

public class ResultUI : MonoBehaviour
{

   // [SerializeField] private TMP_Text scoretext;

    //private void Start()
    //{
    //    scoretext.text = GameData.FinalScore.ToString();
    //}

    public TMP_Text scoreText;
    public TMP_InputField initialsInput;

    void Start()
    {
        scoreText.text = GameData.PlayerName + " and I caught "+ GameData.FinalScore.ToString() + " jellyfish!";
    }
}