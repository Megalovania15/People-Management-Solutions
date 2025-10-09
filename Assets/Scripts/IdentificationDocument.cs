using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class IdentificationDocument : MonoBehaviour, IDocument
{
    public GameObject openDocument;

    //ID Data
    [field: SerializeField]
    public string Name { get; set; }
    [field: SerializeField]
    public string Nationality { get; set; }
    [field: SerializeField]
    public long IDNumber { get; set; }
    public DateTime DateOfBirth { get; set; }
    public DateTime ExpiryDate { get; set; }

    private TMP_Text documentName;
    private DocumentUISpawner docUISpawner;

    Dictionary<string, int> fieldOrderDict = new Dictionary<string, int>();

    //Graphical Representation
    private List<TMP_Text> documentFields = new List<TMP_Text>();

    public IdentificationDocument()
    {
        var fields = new string[]
        {
            "Name",
            "Date of Birth",
            "ID Number",
            "Nationality",
            "Expiry Date"
        };
        for (int i = 0; i < fields.Length; i++)
        {
            fieldOrderDict[fields[i]] = i;
        }
        documentFields.AddRange(Enumerable.Repeat<TMP_Text>(null, fields.Length));
    }

    void Awake()
    {
        docUISpawner = GetComponent<DocumentUISpawner>();
    }

    void Start()
    {
        //openDocument = docUISpawner.CreateNewDocUI();
        openDocument = GameObject.Find("Canvas").transform.Find("Document").gameObject;
        openDocument.SetActive(true);
        documentName = GetComponentInChildren<TMP_Text>();

        documentName.text = "ID_" + Name;

        //var textFields = docUISpawner.FindFields(openDocument.transform);
        var textFields = GameObject.FindGameObjectsWithTag("IDTextField");

        foreach (var field in textFields)
        {
            var index = fieldOrderDict[field.transform.parent.name];

            documentFields[index] = field.GetComponent<TMP_Text>();
            print(field.name);
        }
        openDocument.SetActive(false);
    }

    string FormatDate(DateTime dateToFormat)
    {
        string dateOfBirth = dateToFormat.ToString("dd/MM/yyyy");
        return dateOfBirth;
    }

    public void FillFields()
    {
        if (openDocument.activeSelf == true)
        {
            List<string> documentData = CreateList();

            for (int i = 0; i < documentData.Count; i++)
            {
                documentFields[i].text = documentData[i];
            }
        }
    }

    List<string> CreateList()
    {
       return new List<string>() {Name, FormatDate(DateOfBirth), IDNumber.ToString(), 
           Nationality, FormatDate(ExpiryDate) };
    }
}
