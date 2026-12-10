using UnityEngine;

public class enemy : MonoBehaviour
{
    public GameObject bog;
    public UI uii;

    //Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Update()
    {
        uii = FindAnyObjectByType<UI>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            bog.SetActive(false);
            uii.score = uii.score + 100;
        }
        
    }
}