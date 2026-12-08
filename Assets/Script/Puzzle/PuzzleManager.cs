
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PuzzleManager : MonoBehaviour
{
    [SerializeField] public GearTimer timer;
    [SerializeField] private GearPosTrack[] targets;

    [SerializeField] private float accuracyFactor;
    [SerializeField] private float timeBonus;
    [SerializeField] private int maxScore;
    public static PuzzleManager Phil { get; private set; }
    [HideInInspector] public bool submitted;
    private bool started;
    void Awake()
    {
        if (Phil != null && Phil != this)
        {
            Destroy(gameObject);
            return;
        }
        Phil = this;
    }
    void OnDestroy()
    {
        if (Phil == this) Phil = null;
    }
    void Update()
    {
        if ((Keyboard.current.eKey.isPressed || Keyboard.current.qKey.isPressed) && !started)
        {
            StartTimer();
        }
        if (started && Keyboard.current.spaceKey.isPressed)
        {
            SubmitPuzzle();
        }
    }
    internal void StartTimer()
    {
        started = true;
        timer.TimerStart();
    }
    internal void SubmitPuzzle()
    {
        submitted = true;
        timer.TimerStop();
        Debug.Log("Submitted, Score: " + CaclculateScore());
    }
    private float CalculateTotalAccuracy()
    {
        float accuracy = 0f;
        for (int i = 0; i < targets.Length; i++)
        {
            accuracy += targets[i].CalculateAccuracy();
        }
        accuracy /= targets.Length;
        return accuracy;
    }
    private int CaclculateScore()
    {
        float timeLeft = timer.GetTimeLeft();
        float timeLimit = timer.GetTimeLimit();
        float accuracy = CalculateTotalAccuracy();

        return Math.Min((int)(maxScore*Mathf.Pow(accuracy,accuracyFactor)*(1f+timeBonus*timeLeft/timeLimit)),maxScore);
        // base score = accuracy ^ factor   
        // multiply by time bonus
        // caps at maxScore
    } 
}
