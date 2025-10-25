using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    Health HealthScript;
    private int spiderDmg = 1;
    bool isInRange = false;

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.collider.CompareTag("player") && HealthScript == null)
        collision.gameObject.GetComponent<Health>();
        isInRange = true;
    }
    private void OnCollisionExit(Collision collision)
    {
        isInRange = false;
    }

    IEnumerator AttackwhileInRange()
    {
        HealthScript.TakeDmg(spiderDmg);
        yield return new WaitForSeconds(1f);
        if(isInRange == true)
        {
            AttackwhileInRange();
        }
    }
}
