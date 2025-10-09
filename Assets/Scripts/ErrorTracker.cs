using UnityEngine;

public class ErrorTracker : MonoBehaviour
{
    public int CurrentDayErrorCount { get; private set; }
    public int OverallErrorCount { get; private set; }

    public void IncreaseErrorCount()
    {
        CurrentDayErrorCount++;
        OverallErrorCount++;
        print("Errors increased");
    }

    public void ResetCurrentDayErrorCount()
    {
        CurrentDayErrorCount = 0;
    }
}
