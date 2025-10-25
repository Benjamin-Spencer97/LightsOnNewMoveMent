using UnityEngine;

public class WallMarkings : IsIsntSeenParent
{
    [SerializeField] GameObject[] wallMarkings;

    private void Update()
    {
        if (currentlySeen != "MarkedWall")
        {
            IsNotSeen();
        }
    }

    public override void IsSeen()
    {
        foreach (GameObject wallMark in wallMarkings)
        {
            wallMark.SetActive(true);
            Debug.Log("got to here");
        }
    }

    protected override void IsNotSeen()
    {
        foreach (GameObject wallMark in wallMarkings)
        {
            wallMark.SetActive(false);
        }
    }
}
