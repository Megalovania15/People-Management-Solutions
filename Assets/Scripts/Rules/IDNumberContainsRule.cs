using System.Collections.Generic;
using UnityEngine;

public class IDNumberContainsRule : MonoBehaviour, IRule
{
    [SerializeField]
    private int numbersToCheck;

    public HashSet<int> randomNumbers = new HashSet<int>();

    void Awake()
    {
        if (numbersToCheck > 3)
        {
            throw new System.Exception("Cannot assign more than three numbers!");
        }

        while (randomNumbers.Count < numbersToCheck)
        {
            randomNumbers.Add(GenerateRandomNumber());
        }
    }

    public bool Matches(object document)
    {
        var IDDocument = document as IdentificationDocument;
        if (IDDocument != null)
        {
            long temp = IDDocument.IDNumber;

            foreach (int number in randomNumbers)
            {
                if (!isDigitPresent(temp, number))
                {
                    return false;
                }
            }
        }
        return true;
    }
    public string GetDescription()
    {
        List<int> numberList = new List<int>(randomNumbers);

        print(numberList);

        string listDescription = "";

        for(int i = 0; i < numberList.Count; i++)
        {
            if (i != numberList.Count - 1)
            {
                listDescription += numberList[i] + ", ";
            }
            else
            {
                listDescription += numberList[i] + ".";
            }
        }
        string description = "This folder must include documents where the ID Number contains the following digits: " + listDescription;

        return description;
    }

    public string GetRuleError()
    {
        return "The ID Number on the document does not contain the correct digits.";
    }

    int GenerateRandomNumber()
    {
        return Random.Range(0, 10);
    }

    bool isDigitPresent(long numberToCheck, int digitToCheck)
    {
        while (numberToCheck > 0)
        {
            //if the remainder of the number divided by 10 is equal to the digit provided,
            //return true
            if (numberToCheck % 10 == digitToCheck)
            {
                Debug.Log(numberToCheck % 10);
                break;
            }
            //else, divide the number by 10 and try again
            numberToCheck = numberToCheck / 10;
        }
        return (numberToCheck > 0);
    }
}
