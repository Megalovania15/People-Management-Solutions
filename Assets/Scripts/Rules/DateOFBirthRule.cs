using System;
using UnityEngine;

public class DateOFBirthRule : MonoBehaviour, IRule
{
    [field: SerializeField]
    public int MinYear { get; private set; }
    [field: SerializeField]
    public int MaxYear { get; private set; }


    public bool Matches(object document)
    {
        var IDDocument = document as IdentificationDocument;
        if (IDDocument != null)
        {
            if(IDDocument.DateOfBirth.Year >= MinYear && 
                IDDocument.DateOfBirth.Year <= MaxYear)
            return true;
        }
        return false;
    }

    public string GetDescription()
    {
        return $"The folder must contain only documents where the date of birth is " +
            $"between {MinYear} and {MaxYear}.";
    }

    public string GetRuleError()
    {
        return $"The date of birth on the document does not fall between {MinYear} and {MaxYear}.";
    }
}
