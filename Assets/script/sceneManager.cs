using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class sceneManager : MonoBehaviour
{
    public TMP_InputField nameInput;
    public bool isstartt;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void StartGame()
    {
        GameData.PlayerName = nameInput.text.Trim();


        SceneManager.LoadScene(1); 
    }
    

    // Update is called once per frame
    void Update()
    {
        if (isstartt ==true && Input .GetKeyDown(KeyCode.Space ))
        {
            SceneManager.LoadScene(1);
        }
        if (isstartt == false && Input.GetKeyDown(KeyCode.Space))
        {
            SceneManager.LoadScene(0);
        }
    }
}
