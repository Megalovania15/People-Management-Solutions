using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DocumentSpawner : MonoBehaviour
{
    public GameObject documentPrefab;

    [SerializeField]
    private int startingDocs = 5;

    [SerializeField]
    private int numberOfDocsToSpawn = 30;

    [SerializeField]
    private float timeToSpawnNewDoc = 2f;

    [SerializeField]
    private Transform lowerLevelBounds;
    [SerializeField]
    private Transform upperLevelBounds;

    private float minX, maxX;
    private float minY, maxY;

    //this is a list of documents that have been spawned and are in the doc pool
    private List<GameObject> documents = new();
    //this is a list of active documents
    private List<GameObject> activeDocuments = new();

    private RandomiseID randomiseID;

    void Start()
    {
        randomiseID = GetComponent<RandomiseID>();

        minX = lowerLevelBounds.position.x;
        minY = lowerLevelBounds.position.y;
        maxX = upperLevelBounds.position.x;
        maxY = upperLevelBounds.position.y;

        CreateNewDocs();

        StartCoroutine(SpawnNewDoc());
    }

    Vector2 DetermineLocationToSpawn()
    {
        float xPos = Random.Range(minX, maxX);
        float yPos = Random.Range(minY, maxY);

        Vector2 spawnPos = new Vector2(xPos, yPos);
        return spawnPos;
    }

    void InitialiseIDData(GameObject newID)
    {
        IdentificationDocument IDDocument = newID.GetComponent<IdentificationDocument>();
        IDDocument.Name = randomiseID.SelectCharacterName();
        IDDocument.Nationality = randomiseID.SelectNationality();
        IDDocument.DateOfBirth = randomiseID.DetermineDateOfBirth();
        IDDocument.ExpiryDate = randomiseID.DetermineExpiryDate();
        IDDocument.IDNumber = randomiseID.IDNumberGeneration();
    }

    public void ClearRemainingDocs()
    {
        foreach (var document in documents)
        {
            Destroy(document);
        }
        foreach (var document in activeDocuments)
        { 
            Destroy(document);
        }
    }

    //creates all the documents for the current day and adds them to a list/pool
    public void CreateNewDocs()
    {
        for (int i = 0; i < numberOfDocsToSpawn; i++)
        {
            GameObject newDoc = Instantiate(documentPrefab, DetermineLocationToSpawn(), Quaternion.identity);
            InitialiseIDData(newDoc);
            documents.Add(newDoc);
            newDoc.SetActive(false);
        }

        for (int i = 0; i <= startingDocs; i++)
        {
            RemoveLastDocFromList();
        }
    }

    IEnumerator SpawnNewDoc()
    {
        while (documents.Count > 0)
        {
            RemoveLastDocFromList();
            yield return new WaitForSeconds(timeToSpawnNewDoc);
        }
    }

    //removes the last document from the document pool, and adds it to the
    //active documents list.
    void RemoveLastDocFromList()
    {
        var lastItem = documents[documents.Count - 1];
        lastItem.gameObject.SetActive(true);
        documents.Remove(lastItem);
        activeDocuments.Add(lastItem);
    }
}
