using System;
using UnityEditor.PackageManager;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Events;

enum FlashLightStatus
{
    None,
    Blue, 
    Yellow, 
    Red,
    off
}

public class FlashLight : MonoBehaviour
{
   // public GameObject flashLightObj;
    public GameObject On;
    public GameObject FLGreen;
    public GameObject FLRed;
    public GameObject Off;

    public static UnityEvent <string, int> HitMarkedWall = new UnityEvent<string, int>();



    private int fLDmg = 1;
    public int fLStatusColour = 1;
    public string whatIsSeen;

    void Start()
    {
        On.SetActive(true);
        FLGreen.SetActive(false);
        FLRed.SetActive(false);
        Off.SetActive(false);
    }

    void Update()
    {
        //if(Physics.Raycast(transform.position, transform.TransformDirection(Vector3.up), out RaycastHit hitInfo, 10f))
        //{
        //    whatIsSeen = hitInfo.collider.gameObject.tag;
           
        //    Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.up) * 10f, Color.green);
        //    if (hitInfo.collider.CompareTag("MarkedWall") && fLStatusColour == 1)
        //    {
        //        hitInfo.collider.gameObject.GetComponent<WallMarkings>().IsSeen();
        //    }
        //    if (hitInfo.collider.CompareTag("RotateWall") && fLStatusColour == 2)
        //    {
        //        hitInfo.collider.gameObject.GetComponent<WallRotate>().IsSeen();
        //    }
        //    if (hitInfo.collider.CompareTag("Enemy") && fLStatusColour == 3)
        //    {
        //        hitInfo.collider.gameObject.GetComponent<AiMovement>().IsSeen();
        //        hitInfo.collider.gameObject.GetComponent<Health>().TakeDmg(fLDmg);
        //    }
        //    if (hitInfo.collider.CompareTag("Rotate&Mark") && fLStatusColour == 1)
        //    {
        //        hitInfo.collider.gameObject.GetComponent<WallMarkings>().IsSeen();
        //        Debug.Log("hello");
        //    }
        //    if (hitInfo.collider.CompareTag("Rotate&Mark") && fLStatusColour == 2)
        //    {
        //        hitInfo.collider.gameObject.GetComponent<WallRotate>().IsSeen();
        //    }
        //}

    }//daibsfbsblsdg;o

    public void FLCurrent()
    {
        if (fLStatusColour < 3)
        {
            fLStatusColour++;
        }
        else
        {
            fLStatusColour = 1;
        }

        switch (fLStatusColour)
        {
            case 1:
                On.SetActive(true);
                FLGreen.SetActive(false);
                FLRed.SetActive(false);
                Off.SetActive(false);
                break;
            case 2:
                FLGreen.SetActive(true);
                On.SetActive(false);
                FLRed.SetActive(false);
                Off.SetActive(false);
                break;
            case 3:
                FLRed.SetActive(true);
                FLGreen.SetActive(false);
                On.SetActive(false);
                Off.SetActive(false);
                break;
        }
    }


}
