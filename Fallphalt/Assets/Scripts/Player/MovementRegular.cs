using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class MovementRegular : MonoBehaviour
{
    // Calls to components character may have
    private Rigidbody2D rb;
    private BoxCollider2D coll;

    // Just to check for layers
    public LayerMask groundLayers;

    // Movement variables
    private Vector2 moveInput;
    public float moveSpeed = 5f;
    public float sprintMultiplier = 2f;
    public float jumpForce = 5f;

    // Checks
    private bool isLadder;
    private bool isClimbing;
    private bool isSprinting;
    private bool isFacingRight = false;
    private bool dashUnlocked = false;

    // Animation shtuff
    private Animator anim;

    // Dash variables
    private float dashSpeed = 15f;
    private float dashDuration = 0.5f;
    private float dashTimer;
    private float dashDirection;

    //Audio
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] defaultFootsteps;
    [SerializeField] private SurfaceFootsteps[] surfaceFootsteps;
    [SerializeField] private float footstepInterval = 0.35f;

    private float footstepTimer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

    }

    void Update()
    {
        // Continuously read movement (x = horizontal, y = vertical)
        moveInput = UserInput.instance.controls.Player.Move.ReadValue<Vector2>();
        anim.SetFloat("Move X", moveInput.x);

        if (Mathf.Abs(moveInput.x) > 0.01f)
        {
            anim.SetFloat("Last Move X", Mathf.Sign(moveInput.x));
        }

        if (UserInput.instance.controls.Player.Jump.WasPressedThisFrame() && IsGrounded())
        {
            Jump();
            anim.SetTrigger("Jump");
        }

        // Safer sprint check that never gets stuck at double speed
        isSprinting = UserInput.instance.controls.Player.Sprint.IsPressed();

        if (isLadder && Mathf.Abs(moveInput.y) > 0f)
        {
            isClimbing = true;
        }

        TryDash();
        UpdateFootsteps();
        float vertical = Input.GetAxis("Vertical");

    }

    private void FixedUpdate()
    {
        if (dashTimer > 0f)
        {
            dashTimer -= Time.fixedDeltaTime;

            rb.velocity = new Vector2(
                dashDirection * dashSpeed,
                rb.velocity.y);

            return;
        }

        float currentSpeed = isSprinting
            ? moveSpeed * sprintMultiplier
            : moveSpeed;

        // Normal horizontal movement
        rb.velocity = new Vector2(
            moveInput.x * currentSpeed,
            rb.velocity.y);

        if (isClimbing)
        {
            rb.gravityScale = 0f;
            rb.velocity = new Vector2(
                rb.velocity.x,
                moveInput.y * currentSpeed);
        }
        else
        {
            rb.gravityScale = 3.5f;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ladder"))
        {
            isLadder = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Ladder"))
        {
            isLadder = false;
            isClimbing = false;
        }
    }

    // Here to check if grounded
    bool IsGrounded()
    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, 0.1f, groundLayers);
    }

    private void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpForce);
    }

    public void UnlockDash()
    {
        dashUnlocked = true;
        Debug.Log("Dash unlocked");
    }

    private void TryDash()
    {
        if (!dashUnlocked)
        {
            return;
        }

        if (UserInput.instance.controls.Player.Dash.WasPressedThisFrame())
        {
            Dash();
            Debug.Log("Yeah he dashed");
        }
    }

    private void Dash()
    {
        dashTimer = dashDuration;
        dashDirection = moveInput.x;

        if (Mathf.Abs(dashDirection) < 0.01f)
        {
            dashDirection = transform.localScale.x >= 0f ? 1f : -1f;
        }

        rb.velocity = new Vector2(dashDirection * dashSpeed, rb.velocity.y);
    }

    [System.Serializable]
    private class SurfaceFootsteps
    {
        public string surfaceTag;
        public AudioClip[] clips;
    }

    private void UpdateFootsteps()
    {
        bool isWalking = Mathf.Abs(moveInput.x) > 0.01f;
        bool isOnGround = IsGrounded();

        if (!isWalking || !isOnGround)
        {
            footstepTimer = 0f;
            return;
        }

        footstepTimer -= Time.deltaTime;

        if (footstepTimer <= 0f)
        {
            PlayFootstep();
            footstepTimer = footstepInterval;
        }
    }

    private void PlayFootstep()
    {
        if (audioSource == null)
        {
            Debug.LogWarning("No AudioSource is assigned to MovementRegular.");
            return;
        }

        RaycastHit2D groundHit = Physics2D.Raycast(
            coll.bounds.center,
            Vector2.down,
            coll.bounds.extents.y + 0.15f,
            groundLayers);

        AudioClip[] clips = defaultFootsteps;

        if (groundHit.collider != null && surfaceFootsteps != null)
        {
            foreach (SurfaceFootsteps surface in surfaceFootsteps)
            {
                if (groundHit.collider.CompareTag(surface.surfaceTag))
                {
                    clips = surface.clips;
                    break;
                }
            }
        }

        if (clips == null || clips.Length == 0)
        {
            Debug.LogWarning("No footstep clips are assigned.");
            return;
        }

        AudioClip clip = clips[Random.Range(0, clips.Length)];

        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}