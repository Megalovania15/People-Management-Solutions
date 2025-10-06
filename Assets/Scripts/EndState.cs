using TMPro;
using UnityEngine;

public class EndState : MonoBehaviour
{
    public GameObject dayEndDialogue;
    public TMP_Text dayEndDialogueField;
    public GameObject terminationScreen;
    public TMP_Text terminationBody;
    public TerminationEmail missedQuota;
    public TerminationEmail documentErrors;
    public TerminationEmail dayEnd;
    public TerminationEmail finalDayComplete;

    private Timer timer;
    private Quota quota;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = FindFirstObjectByType<Timer>();
        quota = FindFirstObjectByType<Quota>();
    }

    // Update is called once per frame
    void Update()
    {
        if (quota.QuotaReached())
        {
            if (Timer.currentDayAndTime.Day == 5 && !terminationScreen.activeSelf)
            {
                CompletedFifthDay();
            }
            else if (!dayEndDialogue.activeSelf)
            {
                SuccessfulDay();
            }
        }
        else if(timer.EndDayElapsed() && !terminationScreen.activeSelf)
        {
            MissedQuotaTermination();
        }
    }

    void MissedQuotaTermination()
    {
        terminationScreen.SetActive(true);
        terminationBody.text = missedQuota.emailBody;
        Time.timeScale = 0;
    }

    public void DocumentErrorTermination()
    {
        terminationScreen.SetActive(true);
        terminationBody.text = documentErrors.emailBody;
        Time.timeScale = 0;
    }

    public void SuccessfulDay()
    {
        dayEndDialogue.SetActive(true);
        var textToShow = dayEnd.emailBody + $"\n\nErrors made today: {Folder.DayErrorCount}.";
        dayEndDialogueField.text = textToShow;print("textToShow : "+ textToShow);
        print("textToShow : " + dayEndDialogueField.text);
        Time.timeScale = 0;
    }

    public void CompletedFifthDay()
    {
        terminationScreen.SetActive(true);
        finalDayComplete.emailBody += $"\n\nErrors made today: {Folder.DayErrorCount}." +
            $"\n\nErrors made overall: {Folder.OverallErrorCount}.";
        terminationBody.text = finalDayComplete.emailBody;
        Time.timeScale = 0;
    }
}
