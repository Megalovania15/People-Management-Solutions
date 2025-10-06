using UnityEngine;

public class OppositeNationalityRule : MonoBehaviour, IRule
{
    //a rule to place people who do not fulfill the nationality rule into the folder with
    //this rule
    [field: SerializeField]
    public string[] OtherNationalities { get; private set; }

    public bool Matches(object document)
    {
        var IDDocument = document as IdentificationDocument;
        if (IDDocument != null)
        {
            for (int i = 0; i < OtherNationalities.Length; i++)
            {
                if (IDDocument.Nationality == OtherNationalities[i])
                {
                    return true;
                }
            }
        }

        return false;
    }
    public string GetDescription()
    {
        return $"The folder must contain only documents with people from one of the other nationalities.";
    }

    public string GetRuleError()
    {
        return "A document with the incorrect nationality was added.";
    }
}
