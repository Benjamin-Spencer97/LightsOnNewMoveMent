using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class AiMovement : IsIsntSeenParent
{
    NavMeshAgent navMeshAgent; 
    Transform target; 
    public Transform spawnPoint;

    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        target = GameObject.FindGameObjectWithTag("Player").transform; //Find the Player object to use it as the target
        //change to target flashlight transform as we should already have this
    }

    void Update()
    {
        navMeshAgent.SetDestination(target.position); //Move towards the target aka the Player
    }

    public override void IsSeen()
    {
        StartCoroutine(ChangeTarget());
    }
  
    private IEnumerator ChangeTarget()
    {
        target = spawnPoint;
        navMeshAgent.speed = 14f;
        yield return new WaitForSeconds(5f);
        navMeshAgent.speed = 7f;
        target = GameObject.FindGameObjectWithTag("Player").transform;
    }
}
