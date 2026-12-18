using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(AudioSource))]
public class JumpAudio : MonoBehaviour
{
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private float velocityThreshold = 0.05f;

    private AudioSource audioSource;
    private Rigidbody2D playerRb;
    private bool wasGroundedLastFrame;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        playerRb = GetComponentInParent<Rigidbody2D>();
    }

    private void Update()
    {
        if (playerRb == null || jumpClip == null)
            return;

        bool isGroundedNow = Mathf.Abs(playerRb.linearVelocity.y) <= velocityThreshold;

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && isGroundedNow && wasGroundedLastFrame)
        {
            audioSource.PlayOneShot(jumpClip);
        }

        wasGroundedLastFrame = isGroundedNow;
    }
}