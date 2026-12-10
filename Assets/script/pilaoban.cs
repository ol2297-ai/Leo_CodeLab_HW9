using UnityEngine;

public class pilaoban : MonoBehaviour
{
    public float speed = 3f;
    public Vector2 direction = Vector2.right;
    public int moneyCost = 10;

    void Start()
    {
        Destroy(gameObject, 10f);
    }

    void Update()
    {
        transform.Translate(
            direction.normalized * speed * Time.deltaTime,
            Space.World
        );
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Attack"))
        {
            // 在这里调用你自己的扣钱代码

            Destroy(gameObject);
        }
    }
}
