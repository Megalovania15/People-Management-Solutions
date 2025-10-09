using System.Collections.Generic;
using UnityEngine;

public class DocumentUISpawner : MonoBehaviour
{
    public GameObject documentUIPrefab;
    public Transform canvas;

    void Awake()
    {
        canvas = GameObject.Find("Canvas").transform;
    }

    public GameObject CreateNewDocUI()
    {
        GameObject newDocUI = Instantiate(documentUIPrefab, canvas);
        newDocUI.SetActive(false);
        return newDocUI;
    }

    public List<GameObject> FindFields(Transform docUI)
    {
        List<GameObject> dataFields = new List<GameObject>();

        for(var i = 0; i < docUI.childCount; i++)
        {
            if (docUI.GetChild(i).CompareTag("IDTextField"))
            {
                dataFields.Add(docUI.GetChild(i).gameObject);
                print($"Added to data fields list: {docUI.GetChild(i).gameObject.name}");
            }
        }

        return dataFields;
    }
}
