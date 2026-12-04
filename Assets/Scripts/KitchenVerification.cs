using UnityEngine;
using TMPro;

[DefaultExecutionOrder(100)]
public class KitchenVerification : MonoBehaviour
{
    [Header("UI")]
    public GameObject terminalPanel;
    public GameObject documentPanel;
    public GameObject introPanel;

    public TMP_Text terminalTitle;
    public TMP_Text terminalBody;
    public TMP_Text terminalHint;

    [Header("Player")]
    public PlayerController playerController;

    [Header("Progress")]
    public OfficeBuildingManager officeManager;

    [Header("Kitchen Documents")]
    public OfficeDocument hiddenMessage;
    public OfficeDocument decodingKey;

    [Header("Correct Code")]
    public string correctCode;

    private bool playerNear;
    private bool terminalOpen;
    private bool solved;

    private string enteredCode = "";
    private string statusMessage = "";

    private float previousTimeScale = 1f;

    private bool CanUseTerminal()
    {
        return playerNear &&
               !solved &&
               officeManager.officeDocumentRead &&
               hiddenMessage.HasBeenRead &&
               decodingKey.HasBeenRead &&
               !documentPanel.activeSelf &&
               !introPanel.activeSelf &&
               !terminalPanel.activeSelf &&
               playerController.controlsEnabled;
    }

    private void Update()
    {
        if (terminalOpen)
        {
            HandleInput();
            return;
        }

        if (CanUseTerminal() &&
            Input.GetKeyDown(KeyCode.F))
        {
            OpenTerminal();
        }
    }

    private void LateUpdate()
    {
        if (terminalOpen)
        {
            officeManager.objectiveText.enabled = false;
            officeManager.interactionText.enabled = false;
            return;
        }

        if (CanUseTerminal())
        {
            officeManager.interactionText.enabled = true;

            if (OfficeDocument.GetNearestDocument() != null)
            {
                officeManager.interactionText.text =
                    "[ E ] READ DOCUMENT\n" +
                    "[ F ] USE TERMINAL";
            }
            else
            {
                officeManager.interactionText.text =
                    "[ F ] USE TERMINAL";
            }
        }
    }

    private void OpenTerminal()
    {
        terminalOpen = true;
        enteredCode = "";
        statusMessage = "";

        previousTimeScale = Time.timeScale;

        terminalTitle.text = "KITCHEN VERIFICATION";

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
        if (enteredCode.Length == 3 &&
            enteredCode == correctCode)
        {
            solved = true;

            officeManager.CompleteKitchenPuzzle();

            Debug.Log("Kitchen puzzle solved.");
        }
        else
        {
            statusMessage =
                "<color=#FF4444>INCORRECT CODE. TRY AGAIN.</color>";

            enteredCode = "";
        }
    }

    private void RefreshDisplay()
    {
        if (solved)
        {
            terminalBody.text =
                "<color=#66DD88>CODE ACCEPTED</color>\n\n" +
                "Hidden message successfully decoded.\n\n" +
                "Daniel Reed left another clue " +
                "in the childcare room.\n\n" +
                "Search the childcare room to continue.";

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
            "ENCRYPTED MESSAGE\n\n" +
            "Use the hidden message and decoding key " +
            "to determine the correct three-digit code.\n\n" +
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

        terminalTitle.text =
            "OFFICE VERIFICATION TERMINAL";

        playerController.controlsEnabled = true;

        Time.timeScale = previousTimeScale;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerNear = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerNear = false;
    }
}