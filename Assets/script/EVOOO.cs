using UnityEngine;

public class EVOOO : MonoBehaviour
{
    public GameObject zyg;
    public GameObject Hmbb;
    public GameObject ui;
    public GameObject hat;
     public GameObject prehat;
    
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        Invoke("hatstart", 5f);
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouse.z = transform.position.z;
        transform.position = mouse;
        Vector2 start = transform.position;
        Vector2 direction = transform.right;
       
        if (transform.localScale.x>15)
        {
            Hmbb.SetActive(false);
            ui.SetActive(true);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("FISH")) 
        {
           
            for (int i=0;i<1;i++)
            {

                Invoke("bigger", 0.2f);
            }
        }
      
        if (collision.CompareTag("HAT"))
        {
            
            hat .SetActive(true);
        }
    }

    public void bigger()
    {
        transform.localScale = new Vector3(transform.localScale.x + 0.01f, transform.localScale.y + 0.01f, 1);
        Invoke("bigger2", 0.2f);

    }

    public void bigger2()
    {
        transform.localScale = new Vector3(transform.localScale.x + 0.01f, transform.localScale.y + 0.01f, 1);
        Invoke("bigger3", 0.2f);

    }

    public void bigger3()
    {
        transform.localScale = new Vector3(transform.localScale.x + 0.01f, transform.localScale.y + 0.01f, 1);
        Invoke("bigger4", 0.2f);

    }

    public void bigger4()
    {
        transform.localScale = new Vector3(transform.localScale.x + 0.01f, transform.localScale.y + 0.01f, 1);
        Invoke("bigger5", 0.2f);

    }

    public void bigger5()
    {
        transform.localScale = new Vector3(transform.localScale.x + 0.01f, transform.localScale.y + 0.01f, 1);


    }

    public void hatstart()
    {
        prehat.SetActive(true);
    }
}
