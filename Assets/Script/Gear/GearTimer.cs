using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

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
        if (!timerStarted &&
            (Keyboard.current.eKey.isPressed ||
             Keyboard.current.qKey.isPressed))
        {
            timerStarted = true;
        }

        if (timerStarted)
        {
            timer -= Time.deltaTime;

            if (timer <= 0f)
            {
                timer = 0f;
                timerDone = true;
            }

            UpdateTimerDisplay();
        }
    }

    void UpdateTimerDisplay()
    {
        timerText.text = "Time: " + timer.ToString("F1") + "s";
    }
}