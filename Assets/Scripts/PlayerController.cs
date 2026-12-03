
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float mouseSensitivity = 2f;

    [Header("Footstep Sound")]
    public AudioSource footstepsAudio;

    private Rigidbody rb;
    private float rotationX = 0f;
    private Camera playerCamera;

    public bool controlsEnabled = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerCamera = GetComponentInChildren<Camera>();

        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (footstepsAudio != null)
        {
            footstepsAudio.loop = true;
            footstepsAudio.playOnAwake = false;
            footstepsAudio.Stop();
        }
    }

    void Update()
    {
        if (!controlsEnabled)
        {
            StopFootsteps();
            return;
        }

        LookAround();
        UpdateFootsteps();
    }

    void FixedUpdate()
    {
        if (!controlsEnabled)
            return;

        MovePlayer();
    }

    void MovePlayer()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move =
            transform.right * moveX +
            transform.forward * moveZ;

        rb.MovePosition(
            rb.position +
            move * moveSpeed * Time.fixedDeltaTime
        );
    }

    void UpdateFootsteps()
    {
        if (footstepsAudio == null)
            return;

        bool isMoving =
            Mathf.Abs(Input.GetAxis("Horizontal")) > 0.1f ||
            Mathf.Abs(Input.GetAxis("Vertical")) > 0.1f;

        if (isMoving && Time.timeScale > 0f)
        {
            if (!footstepsAudio.isPlaying)
                footstepsAudio.Play();
        }
        else
        {
            StopFootsteps();
        }
    }

    void StopFootsteps()
    {
        if (footstepsAudio != null &&
            footstepsAudio.isPlaying)
        {
            footstepsAudio.Stop();
        }
    }

    void LookAround()
    {
        float mouseX =
            Input.GetAxis("Mouse X") *
            mouseSensitivity;

        float mouseY =
            Input.GetAxis("Mouse Y") *
            mouseSensitivity;

        transform.Rotate(Vector3.up * mouseX);

        rotationX -= mouseY;

        rotationX = Mathf.Clamp(
            rotationX,
            -70f,
            70f
        );

        if (playerCamera != null)
        {
            playerCamera.transform.localRotation =
                Quaternion.Euler(rotationX, 0f, 0f);
        }
    }

    void OnDisable()
    {
        StopFootsteps();
    }
}
