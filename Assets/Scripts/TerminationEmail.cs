using UnityEngine;
using TMPro;

[CreateAssetMenu(fileName = "TerminationEmail", menuName = "Scriptable Objects/TerminationEmail")]
public class TerminationEmail : ScriptableObject
{
    [TextArea(10, 20)]
    public string emailBody;
}
