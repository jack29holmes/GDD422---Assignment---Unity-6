using UnityEngine;

public class ParallaxController : MonoBehaviour
{
    //Parallax variables: Background's intial position, Camera, determining speed of background relative to the camera
    private float startPos, length;
    public GameObject cam;
    public float parallaxEffect;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position.x;
        length = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    // Update is called once per frame
    void Update()
    {
        //Calculation for background movement
        float distance = cam.transform.position.x * parallaxEffect; // 0 = equal movement with camera, 1 = won't move
        float movement = cam.transform.position.x * (1 - parallaxEffect);

        transform.position = new Vector3(startPos + distance, transform.position.y, transform.position.z);

        //infinite scrolling
        if (movement > startPos + length)
        {
            startPos += length;
        }
        else if (movement < startPos - length)
        {
            startPos -= length;
        }

    }
}
