using UnityEngine;

public class ObstacleController : MonoBehaviour
{
    public float speed = 3;

    public PlayerController playerControllerScript;
    public float leftBound = -15;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //find the player controller script
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        if(playerControllerScript.gameOver == false)
        {
            transform.Translate(Vector3.left * Time.deltaTime * speed);
        }
        if(transform.position.x < leftBound && gameObject.CompareTag("obstacles"))
        {
            Destroy(gameObject);
        }
    }
}
