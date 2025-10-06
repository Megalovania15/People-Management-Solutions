using System.Collections.Generic;
using UnityEngine;

public class BirthMonthRule : MonoBehaviour, IRule
{
    [SerializeField]
    public int BirthMonth1 { get; private set; }
    public int BirthMonth2 { get; private set; }

    void Awake()
    {
        BirthMonth1 = GenerateRandomNumber();
        BirthMonth2 = GenerateRandomNumber();
        while (BirthMonth2 == BirthMonth1)
        { 
            BirthMonth2 = GenerateRandomNumber();
        }
    }

    public bool Matches(object document)
    {
        var IDDocument = document as IdentificationDocument;
        if (IDDocument != null)
        {
            return IDDocument.DateOfBirth.Month == BirthMonth1 ||
                IDDocument.DateOfBirth.Month == BirthMonth2;
        }
        return false;
    }
    public string GetDescription()
    {
        return $"Documents where the birth month is {MonthName(BirthMonth1)}, or " +
            $"{MonthName(BirthMonth2)} must be added to this folder.";
    }

    public string GetRuleError()
    {
        return "The document has the incorrect birth month.";
    }

    int GenerateRandomNumber()
    {
        return Random.Range(1, 13);
    }

    string MonthName(int month)
    {
        switch (month)
        {
            case 1:
                return "January";
            case 2:
                return "February";
            case 3:
                return "March";
            case 4:
                return "April";
            case 5:
                return "May";
            case 6:
                return "June";
            case 7:
                return "July";
            case 8:
                return "August";
            case 9:
                return "September";
            case 10:
                return "October";
            case 11:
                return "November";
            case 12:
                return "December";
            default:
                return "Incorrect value for month.";
        }
    }
}
