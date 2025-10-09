using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class EmailSystem : MonoBehaviour
{
    public GameObject emailObjectPrefab;
    public Transform emailContainer;
    public GameObject emailScreen;
    public TMP_Text emailBody;
    public TMP_Text emailCounterText;

    public int EmailCounter { get; set; }

    public bool IsDayStart { get; set; }

    Vector2 nextEmailPos = new Vector2(21, 0);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        emailScreen.SetActive(true);
        EmailCounter = 1;
        UpdateCounterText();

        var emailObjects = emailContainer.GetComponentsInChildren<RectTransform>();

        //emailObjects.Min((RectTransform transform) => { return transform.localPosition.y; });

        RectTransform min = null;

        foreach (var emailObject in emailObjects)
        {
            if (min == null)
            {
                min = emailObject;
            }
            else if (emailObject.localPosition.y < min.localPosition.y)
            {
                min = emailObject;
            }
        }

        if (min != null)
        { 
            nextEmailPos = new Vector2(min.localPosition.x, min.localPosition.y - 50f);
        }

        Time.timeScale = 0;
    }

    // Update is called once per frame
    void Update()
    {
        /*if (!emailScreen.activeSelf)
        {
            Time.timeScale = 1;
        }*/
    }

    public void SubtractFromCounter()
    {
        if (EmailCounter > 0)
        {
            EmailCounter--;
            UpdateCounterText();
        }
    }

    public GameObject CreateNewEmail(GameObject emailType)
    {
        GameObject newEmail = Instantiate(emailType, nextEmailPos, Quaternion.identity, emailContainer);
        newEmail.GetComponent<RectTransform>().anchoredPosition = nextEmailPos;
        nextEmailPos += new Vector2(0, -50);
        newEmail.GetComponent<Email>().emailBodyField = emailBody;
        EmailCounter++;
        UpdateCounterText();
        return newEmail;
    }

    void UpdateCounterText()
    {
        emailCounterText.text = EmailCounter.ToString();
    }

}
