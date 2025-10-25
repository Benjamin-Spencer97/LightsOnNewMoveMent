using UnityEngine;

public class IsIsntSeenParent : MonoBehaviour
{ 
  public GameObject flashLight;
  protected FlashLight flashLightScript;

  protected string currentlySeen;
  private void Awake()
  {
    GetFlashLight();
  }
    private void Update()
    {
        currentlySeen = flashLightScript.whatIsSeen;
    }
    public virtual void IsSeen()
    {
     //Perform action, appear, rotate, run away
    }  

  protected virtual void IsNotSeen()
  {
    //Perform standard action, remain hidden, remain still, chase player
  }

  protected void GetFlashLight()
    {
        if (flashLight == null)
        {
            flashLightScript = flashLight.GetComponent<FlashLight>();
        }
    }
}
