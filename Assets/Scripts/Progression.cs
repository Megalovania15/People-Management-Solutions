using UnityEngine;

public class Progression : MonoBehaviour
{
    public GameObject[] day1Folders;
    public GameObject[] day2Folders;
    public GameObject[] day3Folders;
    public GameObject[] day4Folders;
    public GameObject[] day5Folders;

    private RandomiseID randomiseID;
    private Quota quotaTracker;
    private DocumentSpawner docSpawner;

    void Start()
    {
        randomiseID = FindFirstObjectByType<RandomiseID>();
        quotaTracker = FindFirstObjectByType<Quota>();
        docSpawner = FindFirstObjectByType<DocumentSpawner>();
    }

    public void EnableFoldersForDay(int currentDay)
    {
        switch (currentDay)
        {
            case 1:
                {
                    EnableFolders(day1Folders);
                    break;
                }
            case 2:
                {
                    EnableFolders(day2Folders);
                    DisableFolders(day1Folders);
                    randomiseID.FindActiveRules();
                    quotaTracker.UpdateQuota();
                    quotaTracker.ResetCurrentProgress();
                    docSpawner.CreateNewDocs();
                    break;
                }
            case 3:
                {
                    EnableFolders(day3Folders);
                    DisableFolders(day2Folders);
                    randomiseID.FindActiveRules();
                    quotaTracker.UpdateQuota();
                    quotaTracker.ResetCurrentProgress();
                    docSpawner.CreateNewDocs();
                    break;
                }
            case 4:
                {
                    EnableFolders(day4Folders);
                    DisableFolders(day3Folders);
                    randomiseID.FindActiveRules();
                    quotaTracker.UpdateQuota();
                    quotaTracker.ResetCurrentProgress();
                    docSpawner.CreateNewDocs();
                    break;
                }
            case 5:
                {
                    EnableFolders(day5Folders);
                    DisableFolders(day4Folders);
                    randomiseID.FindActiveRules();
                    quotaTracker.UpdateQuota();
                    quotaTracker.ResetCurrentProgress();
                    docSpawner.CreateNewDocs();
                    break;
                }
            default:
                Debug.Log("No folders have been assigned.");
                break;
        }
    }

    void EnableFolders(GameObject[] folderArray)
    {
        foreach (GameObject folder in folderArray)
        {
            folder.SetActive(true);
            folder.GetComponent<Folder>().folderProgressObject.SetActive(true);
        }
    }

    void DisableFolders(GameObject[] folderArray)
    {
        foreach (GameObject folder in folderArray)
        {
            folder.SetActive(false);
        }
    }
}
