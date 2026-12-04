
using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class OfficeDocument : MonoBehaviour
{
    [Header("Document content")]
    public string title;

    [TextArea(5, 15)]
    public string body;

    [Header("UI references")]
    public GameObject documentPanel;
    public TMP_Text documentTitle;
    public TMP_Text documentBody;
    public TMP_Text documentHint;

    [Header("Player")]
    public PlayerController playerController;

    public bool HasBeenRead { get; private set; }

    private bool playerNear = false;
    private bool documentOpen = false;

    private string previousTitle;
    private string previousBody;
    private string previousHint;

    private static readonly List<OfficeDocument> documents =
        new List<OfficeDocument>();

    private static OfficeDocument activeDocument;

    private void OnEnable()
    {
        if (!documents.Contains(this))
            documents.Add(this);
    }

    public static OfficeDocument GetNearestDocument()
    {
        if (!ReceptionProgress.DocumentRead)
            return null;

        OfficeDocument nearest = null;
        float nearestDistance = float.MaxValue;

        foreach (OfficeDocument doc in documents)
        {
            if (doc == null ||
                !doc.isActiveAndEnabled ||
                !doc.playerNear ||
                doc.playerController == null)
                continue;

            BoxCollider trigger = doc.GetComponent<BoxCollider>();

            Vector3 position = trigger != null
                ? doc.transform.TransformPoint(trigger.center)
                : doc.transform.position;

            float distance = Vector3.Distance(
                position,
                doc.playerController.transform.position
            );

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = doc;
            }
        }

        return nearest;
    }

    private void Update()
    {
        if (documentOpen)
        {
            if (Input.GetKeyDown(KeyCode.Return) ||
                Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                CloseDocument();
            }

            return;
        }

        if (Input.GetKeyDown(KeyCode.E) &&
            activeDocument == null &&
            Time.timeScale > 0f &&
            documentPanel != null &&
            !documentPanel.activeSelf &&
            playerController != null &&
            playerController.controlsEnabled &&
            GetNearestDocument() == this)
        {
            OpenDocument();
        }
    }

    private void OpenDocument()
    {
        if (documentPanel == null ||
            documentTitle == null ||
            documentBody == null ||
            documentHint == null)
            return;

        previousTitle = documentTitle.text;
        previousBody = documentBody.text;
        previousHint = documentHint.text;

        documentOpen = true;
        activeDocument = this;

        documentTitle.text = title;
        documentBody.text = body;
        documentHint.text = "[ ENTER ] CONTINUE";

        documentPanel.SetActive(true);

        playerController.controlsEnabled = false;
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("Document opened: " + title);
    }

    private void CloseDocument()
    {
        documentOpen = false;
        HasBeenRead = true;
        activeDocument = null;

        documentPanel.SetActive(false);

        documentTitle.text = previousTitle;
        documentBody.text = previousBody;
        documentHint.text = previousHint;

        Time.timeScale = 1f;

        if (playerController != null)
            playerController.controlsEnabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("Document read: " + title);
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

    private void OnDisable()
    {
        documents.Remove(this);
        playerNear = false;

        if (documentOpen)
            CloseDocument();
    }
}
