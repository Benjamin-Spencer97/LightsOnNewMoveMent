using UnityEngine;

public class TestingScript : MonoBehaviour
{
    Renderer ren;
    FlashLight FlashLightScript;


    private void Awake()
    {
        ren = GetComponent<Renderer>();
        ren.enabled = false;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (FlashLightScript == null)
        {
            FlashLightScript = other.GetComponent<FlashLight>();
        }
       
        if (other.CompareTag("LightArea") && FlashLightScript.fLStatusColour == 1)
        {
            ren.enabled = true;
        }
    }


    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("LightArea"))
        {
            ren.enabled = false;
        }
    }


}
