
using UnityEngine;

public class ReceptionIntro : MonoBehaviour
{
    public GameObject introPanel;
    public PlayerController playerController;

    private bool introOpen = true;

    private void Start()
    {
        if (introPanel != null)
        {
            introPanel.SetActive(true);
        }

        if (playerController != null)
        {
            playerController.controlsEnabled = false;
        }

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        if (introOpen &&
            (Input.GetKeyDown(KeyCode.Return) ||
             Input.GetKeyDown(KeyCode.KeypadEnter)))
        {
            CloseIntro();
        }
    }

    private void CloseIntro()
    {
        introOpen = false;

        if (introPanel != null)
        {
            introPanel.SetActive(false);
        }

        // Ponovno pokretanje vremena i fizike.
        Time.timeScale = 1f;

        if (playerController != null)
        {
            playerController.controlsEnabled = true;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("Reception intro closed. TimeScale: " +
                  Time.timeScale);
    }
}
