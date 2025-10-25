using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
using UnityEngine.AI;

public class FLBattery : MonoBehaviour
{
    FlashLight FlashLightScript;
    public UIContorls UIContorlsScript;
    int maxBattery = 100;
    int currentBattery;
    int fLStatus = 1;


    private void Awake()
    {
        FlashLightScript = GetComponent<FlashLight>();
        SetMaxBattery();
    }
    private void Start()
    {
        StartCoroutine(DrainBattery(fLStatus));
    }
    void Update()
    {
        fLStatus = FlashLightScript.fLStatusColour;
        
    }
    public void StartDrain()
    {
        StartCoroutine(DrainBattery(fLStatus));
    }
    IEnumerator DrainBattery(int amount)
    {
        if(currentBattery - (amount*3) < 0)
        {
            currentBattery = 0;
            UIContorlsScript.SetUIBarAmount(currentBattery);
            // you die or end game etc etc 
        }
        else
        {
            currentBattery -= amount * 3;
            UIContorlsScript.SetUIBarAmount(currentBattery);
            yield return new WaitForSeconds(1f);
            StartCoroutine(DrainBattery(fLStatus));
        }
    }

    public void SetMaxBattery()
    {
        currentBattery = maxBattery;
        UIContorlsScript.SetMaxValue(maxBattery);
        //add inpput for ui here
    }
}
