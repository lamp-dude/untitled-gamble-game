using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class MovableGear : MonoBehaviour
{
    [SerializeField] private int moveSpeed;
    [SerializeField] private float horizontalRange;
    [SerializeField] private float verticalRange;

    private Vector3 origin;
    void Start()
    {
        origin = transform.position;
    }
    // Update is called once per frame
    void Update()
    {
        Keyboard kb = Keyboard.current;
        Vector3 direction = Vector3.zero;

        if (Math.Abs(transform.position.x - origin.x) < 0.2f)
        {

            if (kb.wKey.isPressed || kb.upArrowKey.isPressed)
                direction.z += 1;

            if (kb.sKey.isPressed || kb.downArrowKey.isPressed)
                direction.z -= 1;
        }
        if (Math.Abs(transform.position.z - origin.z) < 0.2f)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed)
                direction.x -= 1;

            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed)
                direction.x += 1;
        }
        Vector3 loc = transform.position + direction.normalized * moveSpeed * Time.deltaTime;
        loc.x = Math.Clamp(loc.x, -horizontalRange, horizontalRange);
        loc.z = Math.Clamp(loc.z, -verticalRange, verticalRange);
        transform.position = loc;
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Gear gear))
            gear.enabled = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out Gear gear))
            gear.enabled = false;
    }
}
