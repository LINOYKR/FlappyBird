using UnityEngine;

public class MenuBirdHover : MonoBehaviour
{
    [SerializeField] private float hoverHeight = 0.15f;
    [SerializeField] private float hoverSpeed = 2f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        float newY = startPosition.y + Mathf.Sin(Time.time * hoverSpeed) * hoverHeight;

        transform.position = new Vector3(
            startPosition.x,
            newY,
            startPosition.z
        );
    }
}