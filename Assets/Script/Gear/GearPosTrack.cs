using System;
using UnityEngine;

public class GearPosTrack : MonoBehaviour
{
    [SerializeField] private int targetRotation;
    
    private int rotationTolereance = 10;
    private float accuracy;
    private GearInput gearInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(GetComponent<Gear>());
        Debug.Log(GetComponent<Gear>().GetRootGear());
        Debug.Log(gearInput = GetComponent<Gear>().GetRootGear().gameObject.GetComponent<GearInput>());
        gearInput = GetComponent<Gear>().GetRootGear().gameObject.GetComponent<GearInput>();
    }

    public float CalculateAccuracy()
    {
        float error = Math.Abs(Mathf.DeltaAngle(targetRotation,transform.rotation.eulerAngles.y));
        if (error >= rotationTolereance)
        {
            return 0 ;
        }
        accuracy = Mathf.Clamp01(1f - error / rotationTolereance);
        return accuracy;
    }
}
