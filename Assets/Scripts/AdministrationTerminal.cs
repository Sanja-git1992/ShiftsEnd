using UnityEngine;
using TMPro;

public class AdministrationTerminal : MonoBehaviour
{
    [Header("UI")]
    public GameObject terminalPanel;
    public GameObject documentPanel;
    public GameObject introPanel;

    public TMP_Text terminalTitle;
    public TMP_Text terminalBody;
    public TMP_Text terminalHint;
    public TMP_Text interactionText;

    [Header("Player")]
    public PlayerController playerController;

    [Header("Progress")]
    public OfficeBuildingManager officeManager;

    [Header("Final Code")]
    public int employeeID = 413;
    public int kitchenCode;

    private bool playerNear;
    private bool terminalOpen;
    private bool solved;
    private string enteredCode = "";
    private string feedback = "";
    private float previousTimeScale;

    void Update()
    {
        if (terminalOpen)
        {
            HandleInput();
            return;
        }

        if (!playerNear || solved)
            return;

        if (officeManager == null ||
            !officeManager.accessCardCollected)
            return;

        if (documentPanel != null &&
            documentPanel.activeSelf)
            return;

        if (introPanel != null &&
            introPanel.activeSelf)
            return;

        if (terminalPanel.activeSelf)
            return;

        interactionText.text =
            "[ F ] USE ADMINISTRATION TERMINAL";

        if (Input.GetKeyDown(KeyCode.F))
            OpenTerminal();
    }

    void OpenTerminal()
    {
        terminalOpen = true;
        enteredCode = "";
        feedback = "";

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        playerController.controlsEnabled = false;

        interactionText.text = "";
        terminalPanel.SetActive(true);

        terminalTitle.text = "FINAL AUTHORIZATION";

        terminalHint.text =
            "[ ENTER ] VERIFY   [ BACKSPACE ] DELETE\n" +
            "[ ESC ] CLOSE";

        RefreshDisplay();
    }

    void HandleInput()
    {
        if (solved)
        {
            if (Input.GetKeyDown(KeyCode.Return))
                CloseTerminal();

            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CloseTerminal();
            return;
        }

        foreach (char character in Input.inputString)
        {
            if (char.IsDigit(character) &&
                enteredCode.Length < 4)
            {
                enteredCode += character;
                feedback = "";
                RefreshDisplay();
            }
        }

        if (Input.GetKeyDown(KeyCode.Backspace) &&
            enteredCode.Length > 0)
        {
            enteredCode = enteredCode.Substring(
                0, enteredCode.Length - 1);

            RefreshDisplay();
        }

        if (Input.GetKeyDown(KeyCode.Return))
            VerifyCode();
    }

    void RefreshDisplay()
    {
        terminalBody.text =
            "SECURITY DEPARTMENT\n\n" +
            "<color=#55DD77>ACCESS CARD VERIFIED</color>\n\n" +
            "Enter the final authorization code.\n" +
            "Employee ID + kitchen verification code.\n\n" +
            "<size=150%>" +
            (enteredCode.Length == 0 ? "_ _ _" : enteredCode) +
            "</size>\n\n" +
            feedback;
    }

    void VerifyCode()
    {
        int correctCode = employeeID + kitchenCode;

        if (enteredCode == correctCode.ToString())
        {
            solved = true;

            officeManager.CompleteAdministrationPuzzle();

            terminalBody.text =
                "<color=#55DD77>ACCESS GRANTED</color>\n\n" +
                "Final authorization successful.\n\n" +
                "All security requirements have been completed.\n\n" +
                "Proceed to the restricted area.";

            terminalHint.text = "[ ENTER ] CONTINUE";

            Debug.Log("Administration puzzle solved.");
        }
        else
        {
            enteredCode = "";

            feedback =
                "<color=#FF4444>INCORRECT CODE. TRY AGAIN.</color>";

            RefreshDisplay();
        }
    }

    void CloseTerminal()
    {
        terminalOpen = false;
        terminalPanel.SetActive(false);

        Time.timeScale = previousTimeScale;

        playerController.controlsEnabled = true;
        interactionText.text = "";

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerNear = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;

            if (!terminalOpen && interactionText != null)
                interactionText.text = "";
        }
    }
}
