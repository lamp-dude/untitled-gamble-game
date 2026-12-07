using System;
using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.InputSystem;

public class GearPosTrack : MonoBehaviour
{
    [SerializeField] private int targetRotation;
    private int rotationTolereance = 5;
    private float accuracy;
    private bool withInTolerance;
    private GearInput gearInput;
    private bool accuracyCalculated;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(GetComponent<Gear>());
        Debug.Log(GetComponent<Gear>().GetRootGear());
        Debug.Log(gearInput = GetComponent<Gear>().GetRootGear().gameObject.GetComponent<GearInput>());
        gearInput = GetComponent<Gear>().GetRootGear().gameObject.GetComponent<GearInput>();
    }

    // Update is called once per frame
    void Update()
    {
        bool isStill = Mathf.Abs(gearInput.angularVelocity) < 0.001f;
        bool noInput = !Keyboard.current.eKey.isPressed &&
               !Keyboard.current.qKey.isPressed;
        if (isStill && noInput)
        {
            if (!accuracyCalculated)
            {
                CalculateAccuracy();
                accuracyCalculated = true;
            }
            ;
        }
        else
        {
            accuracyCalculated = false;
        }
    }

    private void CalculateAccuracy()
    {
        float error = Math.Abs(Mathf.DeltaAngle(targetRotation,transform.rotation.eulerAngles.y));
        if (error >= rotationTolereance)
        {
            return;
        }
        accuracy = Mathf.Clamp01(1f - error / rotationTolereance) * 100;
        Debug.Log("Accuracy:" + accuracy);
    }
}
