
using UnityEngine;
using TMPro;

public class OfficeBuildingManager : MonoBehaviour
{
    public static OfficeBuildingManager Instance;

    [Header("UI")]
    public TMP_Text objectiveText;
    public TMP_Text interactionText;
    public GameObject documentPanel;
    public GameObject introPanel;
    public GameObject officeTerminalPanel;

    [Header("Office Terminal")]
    public OfficeVerificationTerminal officeTerminal;

    [Header("Office Documents")]
    public OfficeDocument employeeList;
    public OfficeDocument shiftReport;
    public OfficeDocument securityIncident;

    [Header("Puzzle Progress")]
    public bool officeDocumentRead = false;
    public bool kitchenPuzzleSolved = false;
    public bool childcarePuzzleSolved = false;
    public bool accessCardCollected = false;
    public bool administrationPuzzleSolved = false;

    private void Awake()
    {
        Instance = this;
        ReceptionProgress.DocumentRead = false;
    }

    public bool ReceptionCompleted
    {
        get { return ReceptionProgress.DocumentRead; }
    }

    public int DocumentsRead
    {
        get
        {
            int count = 0;

            if (employeeList != null && employeeList.HasBeenRead)
                count++;

            if (shiftReport != null && shiftReport.HasBeenRead)
                count++;

            if (securityIncident != null && securityIncident.HasBeenRead)
                count++;

            return count;
        }
    }

    public bool AllTasksCompleted
    {
        get
        {
            return ReceptionCompleted &&
                   officeDocumentRead &&
                   kitchenPuzzleSolved &&
                   childcarePuzzleSolved &&
                   accessCardCollected &&
                   administrationPuzzleSolved;
        }
    }

    private void LateUpdate()
    {
        bool panelOpen =
            (documentPanel != null && documentPanel.activeInHierarchy) ||
            (introPanel != null && introPanel.activeInHierarchy) ||
            (officeTerminalPanel != null &&
             officeTerminalPanel.activeInHierarchy);

        if (objectiveText != null)
        {
            objectiveText.enabled = !panelOpen;

            objectiveText.text =
                "<color=#E34B4B><b>CURRENT OBJECTIVE</b></color>\n" +
                GetObjective();
        }

        if (interactionText != null)
        {
            interactionText.enabled = !panelOpen;

            if (panelOpen)
            {
                interactionText.text = "";
                return;
            }

            string prompt = "";

            OfficeDocument nearest =
                OfficeDocument.GetNearestDocument();

            if (nearest != null)
            {
                prompt = "[ E ] READ DOCUMENT";
            }

            if (officeTerminal != null &&
                officeTerminal.CanInteract)
            {
                if (prompt != "")
                    prompt += "\n";

                prompt += "[ F ] USE TERMINAL";
            }

            interactionText.text = prompt;
        }
    }

    private string GetObjective()
    {
        if (!ReceptionCompleted)
            return "Read the reception access log.";

        if (DocumentsRead < 3)
            return "Investigate the office.\nDocuments found: " +
                   DocumentsRead + " / 3";

        if (!officeDocumentRead)
            return "Identify the employee.\nFind the office verification terminal.";

        if (!kitchenPuzzleSolved)
            return "Investigate the kitchen.";

        if (!childcarePuzzleSolved)
            return "Search the childcare room.";

        if (!accessCardCollected)
            return "Find the missing access card.";

        if (!administrationPuzzleSolved)
            return "Access the administration terminal.";

        return "Enter the restricted area.";
    }

    public void CompleteOfficeDocument()
    {
        officeDocumentRead = true;
    }

    public void CompleteKitchenPuzzle()
    {
        kitchenPuzzleSolved = true;
    }

    public void CompleteChildcarePuzzle()
    {
        childcarePuzzleSolved = true;
    }

    public void CollectAccessCard()
    {
        accessCardCollected = true;
    }

    public void CompleteAdministrationPuzzle()
    {
        administrationPuzzleSolved = true;
    }
}
