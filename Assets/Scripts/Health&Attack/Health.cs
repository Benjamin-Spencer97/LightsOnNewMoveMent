using UnityEngine;

public class Health : MonoBehaviour
{
    private int maxHealth = 500;
    private int  currentHealth = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        currentHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void TakeDmg(int amount)
    {
        currentHealth -= amount;
        Debug.Log($"health {currentHealth}");
        if (currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }
}
