using UnityEngine;

public class EnemyController : MonoBehaviour
{
    //Speed variable and Enemy Rigidbody
    [SerializeField] private float speed;
    Rigidbody2D rigidbody2d;

    //Timer variables and enemy's direction
    [SerializeField] private float changeTime = 3.0f;
    float timer;
    int direction = 1;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();

        timer = changeTime;
    }

    // Update is called once per frame
    void Update()
    {
       timer -= Time.deltaTime;

       if (timer < 0)
        {
            direction = -direction;
            timer = changeTime;
        }
    }

    //Physics
    void FixedUpdate()
    {
        Vector2 position = rigidbody2d.position;
        position.x = position.x + speed * direction * Time.deltaTime;
        rigidbody2d.MovePosition(position);
    }

    //Damaging the Player
    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerMovement2D player = other.gameObject.GetComponent<PlayerMovement2D>();
        
        if (player != null)
        {
            player.ChangeHealth(-1);
        }
    }
}
