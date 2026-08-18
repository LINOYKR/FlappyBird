using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private float repeatWidth = 19.8f;

    private void Update()
    {
        Move();

        if (transform.position.x <= -repeatWidth)
        {
            Reposition();
        }
    }

    private void Move()
    {
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;
    }

    private void Reposition()
    {
        transform.position += Vector3.right * repeatWidth * 2f;
    }
}