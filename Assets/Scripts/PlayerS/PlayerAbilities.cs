using System.Collections;
using UnityEngine;

public class PlayerAbilities : MonoBehaviour
{
    public GameObject flashLight;
    FLBattery FlBatteryScript;
    FlashLight FlashLightScript;
    PlayerMovement PlayerMovementScript;

    int batteryCount = 3;
    private Coroutine sprintCoroutine;


    private void Awake()
    {
        FlBatteryScript = flashLight.GetComponent<FLBattery>();
        FlashLightScript = flashLight.GetComponent<FlashLight>();
        PlayerMovementScript = GetComponent<PlayerMovement>();

        InputManager.FlashLightChange.AddListener(OnFlashLight);
        InputManager.Reload.AddListener(OnReload);
        InputManager.SprintStart.AddListener(OnSprint);
        InputManager.SprintEnd.AddListener(OnSprintEnd);
    }
    private void OnFlashLight()
    {
        FlashLightScript.FLCurrent();
    } 
    private void OnReload()
    {
        if (batteryCount > 0)
        {
            batteryCount--;
            FlBatteryScript.SetMaxBattery();
            FlBatteryScript.StartDrain();
        }
    }
    private void OnSprint()
    {
        if(sprintCoroutine == null)
        {
            sprintCoroutine = StartCoroutine(Sprint());
        }
    }
    private void OnSprintEnd()
    {
        if(sprintCoroutine != null) sprintCoroutine = null;
        PlayerMovementScript.baseSpeed = 12f;
    }
    IEnumerator Sprint()
    {
        PlayerMovementScript.baseSpeed = PlayerMovementScript.dashSpeed;
        yield return new WaitForSeconds(.5f);
        PlayerMovementScript.baseSpeed = 12f;
    }
    private void UsingCam()
    {

    }
}
