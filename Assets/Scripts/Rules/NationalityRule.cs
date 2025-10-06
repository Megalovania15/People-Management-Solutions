using UnityEngine;

public class NationalityRule : MonoBehaviour, IRule
{
    [field: SerializeField]
    public string ExpectedNationality { get; private set; }

    public bool Matches(object document)
    { 
        var IDDocument = document as IdentificationDocument;
        if (IDDocument != null)
        {
            return IDDocument.Nationality == ExpectedNationality;
        }

        return false;
    }
    public string GetDescription() 
    {
        return $"The folder must contain only documents from {ExpectedNationality}s.";
    }

    public string GetRuleError()
    {
        return "A document with the incorrect nationality was added.";
    }
}
