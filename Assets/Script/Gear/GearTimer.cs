using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using Unity.VisualScripting;
using System;

public class GearTimer : MonoBehaviour
{
    [SerializeField] private float timeLimit = 10f;
    [SerializeField] private TMP_Text timerText;
    private float timer; 
    private bool timerStarted;
    private bool timerDone;

    void Start()
    {
        timer = timeLimit;
        UpdateTimerDisplay();
    }

    void Update()
    {
        if (timerDone) return;
        if (timerStarted)
        {
            timer -= Time.deltaTime;

            // stop timer when submit
            if (timer <= 0f)
            {
                timer = 0f;
                timerDone = true;
                PuzzleManager.Phil.SubmitPuzzle();
            }

            UpdateTimerDisplay();
        }
    }
    public void TimerStart()
    {
        timerStarted = true;
    }
    public void TimerStop()
    {
        timerDone = true;
    }
    public float GetTimeLeft()
    {
        return timer;
    }
    public float GetTimeLimit()
    {
        return timeLimit;
    }
    void UpdateTimerDisplay()
    {
        timerText.text = "Time: " + timer.ToString("F1") + "s";
    }

}