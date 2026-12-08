using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayTime : MonoBehaviour
{
    private float startTime;
    private float stopTime;

    public int minutes;
    public int seconds;

    private TMP_Text timerDisplay;

    [SerializeField] private Image timeLineBarL;
    [SerializeField] private Image timeLineBarR;
    [SerializeField] private float time;
    [SerializeField] private float[] bossTimeSpawn;

    private void Start()
    {
        timerDisplay = GetComponent<TMP_Text>();
    }

    void Update()
    {
        int num = 0;

        float currentRunTime = Time.timeSinceLevelLoad;

        int min = (int)(currentRunTime / 60);
        int sec = (int)(currentRunTime % 60);
        int millisec = (int)(Mathf.Floor((currentRunTime - (sec + min * 60)) * 100));

        timerDisplay.text =
            ((min < 10) ? "0" + min.ToString() : min.ToString()) + ":" +
            ((sec < 10) ? "0" + sec.ToString() : sec.ToString()) + ":" +
            ((millisec < 10) ? "0" + millisec.ToString() : millisec.ToString());

        minutes = min;
        seconds = sec;

        if (time >= bossTimeSpawn[num] && num < bossTimeSpawn.Length - 1)
        {
            num++;
        }

        time += Time.deltaTime;
        timeLineBarL.fillAmount = time / bossTimeSpawn[num];
        timeLineBarR.fillAmount = time / bossTimeSpawn[num];
    }

    #region KOHCTAHT's
    public static PlayTime instance;

    void Awake()
    {
        instance = this;
    }
    #endregion
}
