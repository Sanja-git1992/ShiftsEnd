

using UnityEngine;

[DefaultExecutionOrder(200)]
public class ChildcarePuzzle : MonoBehaviour
{
    [Header("Progress")]
    public OfficeBuildingManager officeManager;
    public OfficeDocument colorInstructions;

    [Header("Player")]
    public PlayerController playerController;
    public Camera playerCamera;

    [Header("UI")]
    public GameObject terminalPanel;

    [Header("Interaction")]
    public float interactionDistance = 1.2f;

    private int currentStep = 0;
    private bool solved = false;

    private string statusMessage = "";
    private float statusUntil = 0f;

    private ColorDrawer[] puzzleObjects;

    private readonly int[] correctSequence =
    {
        1, 2, 3, 4
    };

    private void Start()
    {
        puzzleObjects = GetComponentsInChildren<ColorDrawer>();
    }

    private bool CanInteract()
    {
        return !solved &&
               officeManager.kitchenPuzzleSolved &&
               colorInstructions.HasBeenRead &&
               playerController.controlsEnabled &&
               !officeManager.documentPanel.activeSelf &&
               !officeManager.introPanel.activeSelf &&
               !terminalPanel.activeSelf;
    }

    private ColorDrawer GetTargetDrawer()
    {
        ColorDrawer nearestObject = null;
        float nearestDistance = float.MaxValue;

        Vector3 playerPosition =
            playerController.transform.position;

        foreach (ColorDrawer drawer in puzzleObjects)
        {
            if (drawer == null ||
                !drawer.gameObject.activeInHierarchy)
                continue;

            Collider col = drawer.GetComponent<Collider>();

            if (col == null || !col.enabled)
                continue;

            Vector3 closestPoint =
                col.ClosestPoint(playerPosition);

            float distance = Vector3.Distance(
                playerPosition,
                closestPoint
            );

            if (distance <= interactionDistance &&
                distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestObject = drawer;
            }
        }

        return nearestObject;
    }

    private void Update()
    {
        if (!CanInteract())
            return;

        ColorDrawer drawer = GetTargetDrawer();

        if (drawer != null &&
            Input.GetKeyDown(KeyCode.F))
        {
            ActivateDrawer(drawer);
        }
    }

    private void ActivateDrawer(ColorDrawer drawer)
    {
        if (drawer.drawerNumber ==
            correctSequence[currentStep])
        {
            currentStep++;

            statusMessage =
                "<color=#66DD88>CORRECT OBJECT</color>\n" +
                "Find the next object.";

            if (currentStep == correctSequence.Length)
            {
                solved = true;

                officeManager.CompleteChildcarePuzzle();

                statusMessage =
                    "<color=#66DD88>ALL RIDDLES SOLVED</color>\n" +
                    "Find the missing access card in the toilets.";

                Debug.Log("Childcare puzzle solved.");
            }
        }
        else
        {
            currentStep = 0;

            statusMessage =
                "<color=#FF4444>WRONG OBJECT</color>\n" +
                "Sequence reset. Start again.";
        }

        statusUntil = Time.unscaledTime + 4f;
    }

    private void LateUpdate()
    {
        if (solved)
        {
            if (Time.unscaledTime < statusUntil &&
                playerController.controlsEnabled)
            {
                officeManager.interactionText.enabled = true;
                officeManager.interactionText.text =
                    statusMessage;
            }

            return;
        }

        if (!CanInteract())
            return;

        officeManager.objectiveText.text =
            "<color=#E34B4B><b>CURRENT OBJECTIVE</b></color>\n" +
            "Solve the four riddles.\n" +
            "Objects discovered: " + currentStep + " / 4";

        ColorDrawer drawer = GetTargetDrawer();

        string prompt = "";

        if (drawer != null)
        {
            prompt = "[ F ] INVESTIGATE OBJECT";
        }

        if (Time.unscaledTime < statusUntil)
        {
            prompt = statusMessage + "\n" + prompt;
        }

        officeManager.interactionText.enabled =
            !string.IsNullOrEmpty(prompt);

        officeManager.interactionText.text = prompt;
    }
}
