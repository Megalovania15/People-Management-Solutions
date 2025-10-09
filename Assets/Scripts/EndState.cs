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
    private ErrorTracker errorTracker;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = FindFirstObjectByType<Timer>();
        quota = FindFirstObjectByType<Quota>();
        errorTracker = FindFirstObjectByType<ErrorTracker>();
    }

    // Update is called once per frame
    void Update()
    {
        IsEndOfDay();
    }

    void ActivateMissedQuotaTermination()
    {
        terminationScreen.SetActive(true);
        terminationBody.text = missedQuota.emailBody;
        Time.timeScale = 0;
    }

    public void ActivateErrorTermination()
    {
        terminationScreen.SetActive(true);
        terminationBody.text = documentErrors.emailBody;
        Time.timeScale = 0;
    }

    public void ActivateSuccessfulDay()
    {
        dayEndDialogue.SetActive(true);
        var textToShow = dayEnd.emailBody + $"\n\nErrors made today: " +
            $"{errorTracker.CurrentDayErrorCount}.";
        dayEndDialogueField.text = textToShow;
        errorTracker.ResetCurrentDayErrorCount();
        Time.timeScale = 0;
    }

    public void CompletedFifthDay()
    {
        terminationScreen.SetActive(true);
        finalDayComplete.emailBody += $"\n\nErrors made today: " +
            $"{errorTracker.CurrentDayErrorCount}." +
            $"\n\nErrors made overall: {errorTracker.OverallErrorCount}.";
        terminationBody.text = finalDayComplete.emailBody;
        Time.timeScale = 0;
    }

    public bool IsEndOfDay()
    {
        if (quota.QuotaReached())
        {
            //checking to see if the current day and time is the last day and
            //checking to see whether the termination screen has been activated
            //to indicate that the player has been terminated
            if (Timer.currentDayAndTime.Day == 5 && !terminationScreen.activeSelf)
            {
                CompletedFifthDay();
                return true;
            }
            //if we've reached our quota and the end of day dialogue has not been
            //activated, we activate it
            else if (!dayEndDialogue.activeSelf)
            {
                ActivateSuccessfulDay();
                return true;
            }
        }
        //if the end of the day has elapsed and the player hasn't met the quota, we 
        //enable the temination screen
        else if (timer.EndDayElapsed() && !terminationScreen.activeSelf)
        {
            ActivateMissedQuotaTermination();
            return true;
        }
        return false;
    }
}
