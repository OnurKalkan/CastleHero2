using System.Collections;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public TextMeshProUGUI timerText, recordTime;
    public int timer = 0;
    public HeroPlayer heroPlayer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(TimerCountDown());
        timerText.text = "Time: " + timer.ToString();
        recordTime.text = "Record: " + PlayerPrefs.GetInt("Time", 0).ToString();
    }    

    IEnumerator TimerCountDown()
    {
        yield return new WaitForSeconds(1);
        timer++;
        timerText.text = "Time: " + timer.ToString();
        if (heroPlayer.isAlive == true)
        {
            StartCoroutine(TimerCountDown());
        }
        else
        {
            if (timer > PlayerPrefs.GetInt("Time", 0))
            {
                PlayerPrefs.SetInt("Time", timer);
            }                
        }
    }
}
