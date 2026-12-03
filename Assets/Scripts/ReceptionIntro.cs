
using UnityEngine;

public class ReceptionIntro : MonoBehaviour
{
    public GameObject introPanel;
    public PlayerController playerController;

    private bool introOpen = true;
    private float previousTimeScale = 1f;

    private void Start()
    {
        previousTimeScale = Time.timeScale;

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
    if (Input.GetKeyDown(KeyCode.Return) ||
        Input.GetKeyDown(KeyCode.KeypadEnter))
    {
        Debug.Log("ReceptionIntro: ENTER detected!");

        if (introOpen)
        {
            CloseIntro();
        }
    }
}


    private void CloseIntro()
    {
        introOpen = false;

        if (introPanel != null)
        {
            introPanel.SetActive(false);
        }

        Time.timeScale = previousTimeScale;

        if (playerController != null)
        {
            playerController.controlsEnabled = true;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
