using Unity.VisualScripting;
using UnityEngine;

public class WallRotate : IsIsntSeenParent
{
    private float speedX = 0;
    private float speedY = 0;
    private float speedZ = 0;

    void Update()
    {
        if (currentlySeen != "RotateWall")
        {
            IsNotSeen();
        }
    }

    public override void IsSeen()
    {
        transform.Rotate(360 * speedX * Time.deltaTime, 360 * speedY * Time.deltaTime, 360 * speedZ * Time.deltaTime);
        speedY = .1f;
    }

    protected override void IsNotSeen()
    {
        transform.Rotate(360 * speedX * Time.deltaTime, 360 * speedY * Time.deltaTime, 360 * speedZ * Time.deltaTime);
        speedY = 0f;
    }
}
