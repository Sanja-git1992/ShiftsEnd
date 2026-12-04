
using UnityEngine;
using TMPro;

public class OfficeVerificationTerminal : MonoBehaviour
{
    [Header("UI")]
    public GameObject terminalPanel;
    public GameObject documentPanel;
    public GameObject introPanel;
    public TMP_Text terminalBody;
    public TMP_Text terminalHint;
    public TMP_Text interactionText;

    [Header("Player")]
    public PlayerController playerController;

    [Header("Progress")]
    public OfficeBuildingManager officeManager;

    [Header("Documents")]
    public OfficeDocument[] officeDocuments;

    private bool playerNear = false;
    private bool terminalOpen = false;
    private bool solved = false;

    private string enteredCode = "";
    private string statusMessage = "";

    private const string correctCode = "582";

    private float previousTimeScale = 1f;

    public bool CanInteract
    {
        get
        {
            return playerNear &&
                   !solved &&
                   !terminalOpen &&
                   ReceptionProgress.DocumentRead &&
                   Time.timeScale > 0f &&
                   playerController != null &&
                   playerController.controlsEnabled &&
                   documentPanel != null &&
                   !documentPanel.activeInHierarchy &&
                   introPanel != null &&
                   !introPanel.activeInHierarchy &&
                   AllDocumentsRead();
        }
    }

    private void Start()
    {
        terminalPanel.SetActive(false);
    }

    private void Update()
    {
        if (terminalOpen)
        {
            HandleInput();
            return;
        }

        if (CanInteract && Input.GetKeyDown(KeyCode.F))
        {
            OpenTerminal();
        }
    }

    private bool AllDocumentsRead()
    {
        if (officeDocuments == null ||
            officeDocuments.Length != 3)
            return false;

        foreach (OfficeDocument document in officeDocuments)
        {
            if (document == null || !document.HasBeenRead)
                return false;
        }

        return true;
    }

    private void OpenTerminal()
    {
        terminalOpen = true;
        enteredCode = "";
        statusMessage = "";

        previousTimeScale = Time.timeScale;

        terminalPanel.SetActive(true);
        playerController.controlsEnabled = false;

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        RefreshDisplay();
    }

    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CloseTerminal();
            return;
        }

        if (solved)
        {
            if (Input.GetKeyDown(KeyCode.Return) ||
                Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                CloseTerminal();
            }

            return;
        }

        foreach (char character in Input.inputString)
        {
            if (character >= '0' && character <= '9')
            {
                if (enteredCode.Length < 3)
                {
                    enteredCode += character;
                    statusMessage = "";
                }
            }
        }

        if (Input.GetKeyDown(KeyCode.Backspace))
        {
            if (enteredCode.Length > 0)
            {
                enteredCode = enteredCode.Substring(
                    0, enteredCode.Length - 1);
            }

            statusMessage = "";
        }

        if (Input.GetKeyDown(KeyCode.Return) ||
            Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            VerifyCode();
        }

        RefreshDisplay();
    }

    private void VerifyCode()
    {
        if (enteredCode == correctCode)
        {
            solved = true;

            officeManager.CompleteOfficeDocument();

            Debug.Log("Employee identified: Daniel Reed.");
        }
        else
        {
            statusMessage =
                "<color=#FF4444>ACCESS DENIED. TRY AGAIN.</color>";

            enteredCode = "";
        }
    }

    private void RefreshDisplay()
    {
        if (solved)
        {
            terminalBody.text =
                "<color=#66DD88>IDENTITY CONFIRMED</color>\n\n" +
                "EMPLOYEE: Daniel Reed\n" +
                "DEPARTMENT: IT Support\n" +
                "EMPLOYEE ID: 582\n\n" +
                "A suspicious message was left in the kitchen.\n" +
                "Investigate the kitchen to continue.";

            terminalHint.text = "[ ENTER ] CONTINUE";
            return;
        }

        string displayedCode = "";

        for (int i = 0; i < 3; i++)
        {
            if (i < enteredCode.Length)
                displayedCode += enteredCode[i] + " ";
            else
                displayedCode += "_ ";
        }

        terminalBody.text =
            "SECURITY SYSTEM\n\n" +
            "Enter the employee ID responsible " +
            "for the security incident.\n\n" +
            "<size=42>" + displayedCode + "</size>\n\n" +
            statusMessage;

        terminalHint.text =
            "[ ENTER ] VERIFY   [ BACKSPACE ] DELETE\n" +
            "[ ESC ] CLOSE";
    }

    private void CloseTerminal()
    {
        terminalOpen = false;

        terminalPanel.SetActive(false);

        playerController.controlsEnabled = true;

        Time.timeScale = previousTimeScale;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;
        }
    }
}
