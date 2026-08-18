using UnityEngine;

public class PipeMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;
    }
}