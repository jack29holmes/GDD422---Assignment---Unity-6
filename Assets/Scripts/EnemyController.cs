using UnityEngine;

public class EnemyController : MonoBehaviour
{
    //Collision Detection
    void OnTriggerEnter2D(Collider2D other)
    {
        HealthController controller = other.Getcomponent<HealthController>();

        Debug.Log("Object that entered the trigger: " + other);

        //Only works if the answer is not nothing
        if (controller != null)
        {
            controller.ChangeHealth(1);
            Destory(gameObject);
        }
    }
}
