using TMPro;
using UnityEngine;

public class Quota : MonoBehaviour
{
    public TMP_Text quotaText;

    public GameObject quotaTerminationEmail;

    public GameObject dayEndDialoge;

    [field: SerializeField]
    public int folderQuota { get; set; }
    public int currentCompleteFolders { get; private set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateQuota();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void IncreaseFolderCount()
    {
        currentCompleteFolders++;
        UpdateQuotaText();
    }

    public bool QuotaReached()
    {
        if (currentCompleteFolders >= folderQuota)
        {
            return true;
        }
        return false;
    }

    void UpdateQuotaText()
    {
        quotaText.text = $"{currentCompleteFolders}/{folderQuota} Folders";
    }

    public void UpdateQuota()
    {
        Folder[] spawnedFolders = FindObjectsByType<Folder>(FindObjectsSortMode.None);

        folderQuota = spawnedFolders.Length;

        UpdateQuotaText();
    }

    public void ResetCurrentProgress()
    { 
        currentCompleteFolders = 0;
        UpdateQuotaText();
    }
}
