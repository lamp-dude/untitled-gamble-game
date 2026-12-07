using UnityEngine;

public class Gear : MonoBehaviour
{

    [SerializeField] int gearTeeth = 10;
    [SerializeField] public Gear gearInput;

    private Gear rootGear;
    private bool drive = false;
    private bool initialized = false;
    private float cachedRatio = 1f;



    public Gear GetRootGear()
    {
        return rootGear;
    } 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        drive = !gearInput; // player can move the gear if there is no other input
        Initialize();
    }

    // Update is called once per frame
    void Update()
    {
        if (!drive)
        {
            transform.rotation = Quaternion.Euler(cachedRatio * rootGear.transform.rotation.eulerAngles);
        }
    }
    void Initialize() //VERY BAD, NEED TO BE BETTER
    {
        if (initialized) return;
        if (gearInput == null)
        {
            rootGear = this;
            cachedRatio = 1f;
            return;
        }
        gearInput.Initialize();
        rootGear = gearInput.rootGear;
        cachedRatio = -1 * (gearInput.gearTeeth * 1f / gearTeeth);
        // -1 for rotation direction, 
        initialized = true;
        Debug.Log("rootGear:" + rootGear.name);
        Debug.Log("ratio" + cachedRatio);

    }
}

