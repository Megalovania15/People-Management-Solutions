using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Folder : MonoBehaviour
{
    public GameObject folderProgressObject;
    public Slider folderCompletionBar;
    public TMP_Text folderCompletionText;
    public GameObject folderRuleScreen;
    public TMP_Text folderRuleDescriptions;
    public GameObject warning1Prefab;
    public GameObject warning2Prefab;
    public GameObject folderErrorTermination;

    private int currentNoDocuments = 0;
    [SerializeField]
    private int documentRequirement = 3;

    [SerializeField]
    private int folderDifficulty = 1;

    private float folderCompletion;

    private Quota quotaTracker;
    private EmailSystem emailSystem;
    private EndState endState;
    private ErrorTracker errorTracker;

    private List<IRule> rules = new ();

    void Awake()
    {
        IRule[] foundRules = GetComponents<IRule>();
        foreach (IRule rule in foundRules) 
        {
            rules.Add(rule);
        }

        emailSystem = FindFirstObjectByType<EmailSystem>();
        endState = FindFirstObjectByType<EndState>();

        /*
        var ruleFactory = new IDDocumentRuleFactory(randomiseID.SelectNationality());

        while (folderDifficulty > 0)
        {
            rules.Add(ruleFactory.GetNextRule());
            folderDifficulty--;
        }*/
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        quotaTracker = FindFirstObjectByType<Quota>();
        errorTracker = FindFirstObjectByType<ErrorTracker>();
        folderCompletion = (float)currentNoDocuments / documentRequirement;
        folderCompletionBar.value = folderCompletion;
        folderCompletionText.text = Mathf.RoundToInt(folderCompletion * 100).ToString() + "%";
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateFileCount()
    {
        if (folderCompletion < 1)
        {
            currentNoDocuments += 1;
            folderCompletion = (float)currentNoDocuments / documentRequirement;
            //print(Mathf.RoundToInt(folderCompletion));
            folderCompletionBar.value = folderCompletion;
            folderCompletionText.text = Mathf.RoundToInt(folderCompletion * 100).ToString() + "%";
        }
    }

    public bool IsFolderComplete()
    {
        int roundedFolderCompletion = Mathf.RoundToInt(folderCompletion * 100);

        if (roundedFolderCompletion < 100)
        {
            return false;
        }
        else
        {
            quotaTracker.IncreaseFolderCount();
            return true;
        }
    }

    bool AllRulesMatch(IDocument document)
    {
        foreach (IRule rule in rules)
        {
            if (!rule.Matches(document))
            {
                errorTracker.IncreaseErrorCount();
                ReceiveWarning(rule);
                return false;
            }
        }
        return true;
    }

    void ReceiveWarning(IRule brokenRule)
    {
        if (errorTracker.CurrentDayErrorCount == 1)
        {
            var newEmail = emailSystem.CreateNewEmail(warning1Prefab);
            AddWarningToEmail(brokenRule, newEmail);

        }
        else if (errorTracker.CurrentDayErrorCount == 2)
        {
            var newEmail = emailSystem.CreateNewEmail(warning2Prefab);
            AddWarningToEmail(brokenRule, newEmail);
        }
        else 
        {
            endState.ActivateErrorTermination();
        }
    }

    void AddWarningToEmail(IRule brokenRule, GameObject email)
    {
        string warningBody = $"\n\nReason: {brokenRule.GetRuleError()}";
        email.GetComponent<Email>().emailBody += warningBody;
        //print(warningBody);
    }

    public void UpdateFolderRuleDescriptions()
    {
        if (folderRuleScreen.activeSelf)
        {
            string ruleDescriptions = "Please find the rules for the folder below. " +
                "Each document must meet the rule requirements of this folder.\n";

            foreach(var rule in rules)
            {
                ruleDescriptions += $"\n{rule.GetDescription()}\n";
            }

            folderRuleDescriptions.text = ruleDescriptions;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("File") && folderCompletion < 1)
        {
            IDocument document = other.gameObject.GetComponent<IDocument>();

            if (AllRulesMatch(document))
            {
                UpdateFileCount();
                IsFolderComplete();
            }
            other.gameObject.SetActive(false);


        }
    }
}
