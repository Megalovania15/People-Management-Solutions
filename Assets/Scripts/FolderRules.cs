using UnityEngine;

public class FolderRules : MonoBehaviour
{
    [field: SerializeField]
    public int NumberToCheck { get; private set; }

    [field: SerializeField]
    public string Nationality { get; private set; }

    //Active rules
    [field: SerializeField]
    public bool firstNumberCheck = false;
    [field: SerializeField]
    public bool nationalityCheck = false;

    private Folder folder;

    void Awake()
    {
        folder = GetComponent<Folder>();
    }

    public void CheckNationality(string nationality)
    {
        if (nationality == Nationality)
        {
            UpdateQuotaData();
        }
    }

    //TODO: Update class with proper rules to check for.
    //Check the first number of an ID for example
    public void FirstNumberCheck(long docNumber)
    {
        int temp = FindFirstNumber(docNumber);

        if (temp == NumberToCheck)
        {
            UpdateQuotaData();
            //Debug.Log("Number matches, currency added");
        }
        else 
        {
            Debug.Log("Incorrect document");
        }
    }

    int FindFirstNumber(long docNumber)
    {
        string numberAsString = docNumber.ToString();
        int firstDigit = numberAsString[0] - '0';
        Debug.Log("First number is " + firstDigit);
        return firstDigit;
    }

    void UpdateQuotaData()
    {
        folder.UpdateFileCount();
        folder.CheckFolderCompletion();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("File"))
        {
            IdentificationDocument identificationDoc = other.gameObject.GetComponent<IdentificationDocument>();

            if (firstNumberCheck)
            {
                FirstNumberCheck(identificationDoc.IDNumber);
            }
            if (nationalityCheck)
            { 
                CheckNationality(identificationDoc.Nationality);
            }
        }
    }
}
