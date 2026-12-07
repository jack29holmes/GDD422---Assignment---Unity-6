using UnityEngine;

public class EnemyController : MonoBehaviour
{
    //Collision Detection
    void OnTriggerEnter2D(Collider2D other)
    {
    Debug.Log("Object that entered the trigger: " + other);
    }
}
