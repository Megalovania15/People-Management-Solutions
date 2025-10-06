using UnityEngine;
using TMPro;

public class CreateTerminationEmail : MonoBehaviour
{
    public string EmailBody { get; private set; }
    public CreateTerminationEmail(TerminationEmail email, TMP_Text field)
    {
        EmailBody = email.emailBody;
        field.text = EmailBody;
    }
}
