using System;
using UnityEngine;

public class NotExpiredDocsRule : MonoBehaviour, IRule
{
    private DateTime currentDate;

    void Awake()
    {
        currentDate = Timer.currentDayAndTime;
    }

    void Update()
    {
        if (gameObject.activeSelf)
        {
            currentDate = Timer.currentDayAndTime;
        }
    }

    public bool Matches(object document)
    {
        var IDDocument = document as IdentificationDocument;
        if (IDDocument != null)
        {
            return IDDocument.ExpiryDate >= currentDate;
        }
        return false;
    }
    public string GetDescription()
    {
        return $"Documents that are not expired must be added to this folder.";
    }

    public string GetRuleError()
    {
        return "Document added was expired.";
    }
}
