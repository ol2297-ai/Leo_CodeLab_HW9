using UnityEngine;

public class gamemanager1 : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private Vector2 minPosition = new Vector2(-8f, -4f);
    [SerializeField] private Vector2 maxPosition = new Vector2(8f, 4f);

    private void Start()
    {
        InvokeRepeating(nameof(Spawn), 1f, 1f);
    }

    private void Spawn()
    {
        Vector3 position = new Vector3(
            Random.Range(minPosition.x, maxPosition.x),
            Random.Range(minPosition.y, maxPosition.y),
            0f
        );

        Instantiate(prefab, position, prefab.transform.rotation);
    }
}
