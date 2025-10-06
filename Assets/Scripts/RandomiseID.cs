using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RandomiseID : MonoBehaviour
{
    [SerializeField]
    private string[] firstNames;
    [SerializeField]
    private string[] surnames;
    [SerializeField]
    private string[] countries;

    //give a range of maybe 70 years
    private int day, month, year;

    private NationalityRule[] nationalityRules;
    private IDNumberContainsRule[] IDNumberRules;
    private DateOFBirthRule[] dateOfBirthRules;
    private BirthMonthRule[] birthMonthRules;
    private ExpiredDocsRule[] expiredDocsRules;


    void Awake()
    {
        FindActiveRules();
    }


    public string SelectCharacterName()
    {
        string firstName = firstNames[UnityEngine.Random.Range(0, firstNames.Length)];
        string surname = surnames[UnityEngine.Random.Range(0, surnames.Length)];

        return firstName + " " + surname;
    }

    public string SelectNationality()
    {
        string country = countries[UnityEngine.Random.Range(0, countries.Length)];

        if (DieRoll() <= 50 && nationalityRules.Length > 0)
        {
            int index = UnityEngine.Random.Range(0, nationalityRules.Length);
            country = nationalityRules[index].ExpectedNationality;
        }

        return country;
    }
    //we want the rules to impact how many documents with the required parameters spawn
    //so that it's a little less random.
    //for this to happen, we need to know what the parameter on the rule is, and try and
    //match it

    public DateTime DetermineDateOfBirth()
    {
        year = UnityEngine.Random.Range(1954, 2006);
        month = UnityEngine.Random.Range(1, 13);
        day = UnityEngine.Random.Range(1, 31);

        if (month == 2 && day >= 29)
        {
            day = 28;
        }

        if (DieRoll() <= 50 && dateOfBirthRules.Length > 0)
        {
            int index = UnityEngine.Random.Range(0, dateOfBirthRules.Length);
            year = UnityEngine.Random.Range(dateOfBirthRules[index].MinYear,
                dateOfBirthRules[index].MinYear);
        }

        if (DieRoll() <= 50 && birthMonthRules.Length > 0)
        { 
            int index = UnityEngine.Random.Range(0, birthMonthRules.Length);
            if (DieRoll() < 50)
            {
                month = birthMonthRules[index].BirthMonth1;
            }
            else 
            {
                month = birthMonthRules[index].BirthMonth2;
            }
            //Todo: randomise between the months and set the month of the date of birth
        }

        DateTime dateOfBirth = new DateTime(year, month, day);

        return dateOfBirth;
    }

    public DateTime DetermineExpiryDate()
    {
        year = 2025;
        month = UnityEngine.Random.Range(Timer.currentDayAndTime.Month, 13);
        day = UnityEngine.Random.Range(1, 31);

        if (expiredDocsRules.Length > 0 && DieRoll() <= 30)
        {
            int index = UnityEngine.Random.Range(0, expiredDocsRules.Length);
            year = 2024;
            month = UnityEngine.Random.Range(1, Timer.currentDayAndTime.Month);
        }
        else if (DieRoll() <= 30)
        {
            year = 2024;
            month = UnityEngine.Random.Range(1, Timer.currentDayAndTime.Month);
        }
        

        if (month == 2 && day >= 29)
        {
            day = 28;
        }

        DateTime expiryDate = new DateTime(year, month, day);

        //string expiryDate = $"{day}/{month}/{year}";

        return expiryDate;
    }

    public void FindActiveRules()
    {
        nationalityRules = FindObjectsByType<NationalityRule>(FindObjectsSortMode.None);
        IDNumberRules = FindObjectsByType<IDNumberContainsRule>(FindObjectsSortMode.None);
        dateOfBirthRules = FindObjectsByType<DateOFBirthRule>(FindObjectsSortMode.None);
        birthMonthRules = FindObjectsByType<BirthMonthRule>(FindObjectsSortMode.None);
        expiredDocsRules = FindObjectsByType<ExpiredDocsRule>(FindObjectsSortMode.None);
    }

    float DieRoll()
    {
        return UnityEngine.Random.Range(0, 101);
    }

    //we want to ensure that the digits generated for potentially multiple rules
    //show up in a portion of the IDs
    public long IDNumberGeneration()
    {
        double unitRandom = UnityEngine.Random.Range(0f, 1f);
        long IDNumber = (long)(1000000000.0 + ((10000000000.0 - 1000000000.0) * unitRandom));

        if (DieRoll() <= 60 && IDNumberRules.Length > 0)
        { 
            int index = UnityEngine.Random.Range(0, IDNumberRules.Length);
            //we need to get check if all of the numbers in the HashSet are present
            //in the IDNumber. Which means we may need a loop
            while (!AllRequiredDigitsPresent(IDNumber, IDNumberRules[index].randomNumbers))
            {
                unitRandom = UnityEngine.Random.Range(0f, 1f);
                IDNumber = (long)(1000000000.0 + ((10000000000.0 - 1000000000.0) * unitRandom));
            }
            
        }
        
        return IDNumber;
    }

    bool AllRequiredDigitsPresent(long numberToCheck, HashSet<int> digitsToCheck)
    {
        foreach (int requiredNumber in digitsToCheck)
        {
            if (!IsDigitPresent(numberToCheck, requiredNumber))
            {
                return false;
            }
        }
        return true;
    }

    bool IsDigitPresent(long numberToCheck, int digitToCheck)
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
