using UnityEngine;

public class HealthController : MonoBehaviour

{
    //Player Health - Added by Jack
    [SerializeField] private int maxHealth = 5;
    int currentHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //void ChangeHealth (int health)
    //{
     //   currentHealth = 
   // }
}
