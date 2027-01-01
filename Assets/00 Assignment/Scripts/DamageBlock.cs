using UnityEngine;

public class DamageController : MonoBehaviour
{
    //Collision Detection
    void OnTriggerStay2D(Collider2D other)
    {
        PlayerMovement2D controller = other.GetComponent<PlayerMovement2D>();

        //Debug.Log("Object that entered the trigger: " + other);

        //Only works if the answer is not nothing
        if (controller != null)
        {
            controller.ChangeHealth(-1);
        }
    }
}
