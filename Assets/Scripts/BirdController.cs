using System.Diagnostics;
using UnityEngine;
using UnityEngine.InputSystem;

public class BirdController : MonoBehaviour
{
    [SerializeField] private float flapForce = 5f;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip flapSound;

    private Rigidbody2D birdRigidbody;

    private void Awake()
    {
        birdRigidbody = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            Flap();
        }
    }

    private void Flap()
    {
        birdRigidbody.linearVelocity = Vector2.up * flapForce;
        audioSource.PlayOneShot(flapSound);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        gameManager.GameOver();
    }
}