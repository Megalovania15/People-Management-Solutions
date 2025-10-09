using System;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public TMP_Text dateField;
    public TMP_Text timeField;

    public GameObject dayEndDialogue;
    public GameObject terminationScreen;

    public static DateTime currentDayAndTime;
    private DateTime endDayAndTime;

    [SerializeField]
    private int day, month, year;

    private int hour = 9;

    private Progression progression;
    private DocumentSpawner docSpawner;
    private EndState endState;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        progression = FindFirstObjectByType<Progression>();
        docSpawner = FindFirstObjectByType<DocumentSpawner>();
        endState = FindFirstObjectByType<EndState>();

        dayEndDialogue.SetActive(false);

        currentDayAndTime = new DateTime(year, month, day, hour, 0, 0);
        endDayAndTime = new DateTime(year, month, day, hour + 8, 0, 0);
        dateField.text = currentDayAndTime.ToString("dd/MM/yy");
        timeField.text = currentDayAndTime.ToString("HH:mm");

        progression.EnableFoldersForDay(currentDayAndTime.Day);
    }

    // Update is called once per frame
    void Update()
    {
        if (!endState.IsEndOfDay())
        {
            currentDayAndTime = currentDayAndTime.AddMinutes(Time.deltaTime);
            timeField.text = currentDayAndTime.ToString("HH:mm");
        }
    }

    public bool EndDayElapsed()
    {
        if (currentDayAndTime >= endDayAndTime)
        {
            return true;
        }
            return false;
    }

    /*public void EndDay()
    {
        Time.timeScale = 0;
        //dayEndDialogue.SetActive(true);
        //Todo: trigger some progression logic here or when clicking the next day.
    }*/

    //separate some of this logic out, also need to rework some of it
    public void NextDay()
    {
        Time.timeScale = 1;
        //increment the day and set a new DateTime for the current day "resetting" the time
        day++;

        currentDayAndTime = new DateTime(year, month, day, hour, 0, 0);
        endDayAndTime = endDayAndTime.AddDays(1);

        dateField.text = currentDayAndTime.ToString("dd/MM/yy");
        timeField.text = currentDayAndTime.ToString("HH:mm");
        docSpawner.ClearRemainingDocs();
        progression.EnableFoldersForDay(currentDayAndTime.Day);
        dayEndDialogue.SetActive(false);
    }
}
