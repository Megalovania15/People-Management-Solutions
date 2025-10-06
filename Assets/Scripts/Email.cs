using System;
using TMPro;
using UnityEngine;

public class Email : MonoBehaviour
{
    [Header("Text Fields")]
    public TMP_Text subjectField;
    public TMP_Text authorField;
    public TMP_Text emailBodyField;
    public TMP_Text dateField;

    [field: SerializeField]
    public string EmailSubject { get; private set; }
    [field: SerializeField]
    public string EmailAuthor { get; private set; }
    [TextArea(1, 20)]
    public string emailBody;
    private DateTime dateReceived;

    private EmailSystem emailSystem;

    void Start()
    {
        emailSystem = FindFirstObjectByType<EmailSystem>();

        dateReceived = Timer.currentDayAndTime;
        subjectField.text = EmailSubject;
        authorField.text = EmailAuthor;
        dateField.text = dateReceived.ToString("dd MMM");
    }

    public void UpdateBody()
    {
        emailBodyField.text = emailBody;
        subjectField.fontStyle = FontStyles.Normal;
        authorField.fontStyle = FontStyles.Normal;
        dateField.fontStyle = FontStyles.Normal;
    }

    public void ReadEmail()
    {
        emailSystem.SubtractFromCounter();
    }
}
