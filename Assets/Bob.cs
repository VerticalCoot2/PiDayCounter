using System;
using TMPro;
using UnityEngine;

public class Bob : MonoBehaviour
{
    DateTime piDay;
    [SerializeField] TMP_Text text;
    [SerializeField] bool PIIDAAYY = false;
    DateTime now = DateTime.Now;

    void Awake()
    {
        if (now.Month == 3 && now.Day == 14)
        {
            PIIDAAYY = true;
        }
        else if (now.Month <= 3)
        {
            Debug.Log("Patya");
            if (now.Day > 14 && now.Month == 3)
            {
                piDay = Convert.ToDateTime((now.Year) + " 03 14 15:00:00");
                PIIDAAYY = false;
            }
            else
            {
                piDay = Convert.ToDateTime((now.Year - 1) + " 03 14 15:00:00");
                PIIDAAYY = false;
            }
        }
        else
        {
            piDay = Convert.ToDateTime((now.Year) + " 03 14 15:00:00");
            PIIDAAYY = false;
        }
    }

    void Update()
    {
        now = DateTime.Now;
        TimeSpan timeSpan = now - piDay;

        if(PIIDAAYY)
        {
            text.text = "IT'S π DAY!";
        }
        else
        {
            text.text = "πNap+" + Convert.ToString(Math.Floor(timeSpan.TotalDays));
        }
    }
}
