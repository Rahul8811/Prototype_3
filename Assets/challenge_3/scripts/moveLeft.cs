using UnityEngine;

public class moveLeft : MonoBehaviour

{
    
    public float speed = 10f;
    private BallonController ballonControllerScript;
    public float leftBound = -10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ballonControllerScript = GameObject.Find("Player").GetComponent<BallonController>();
    }

    // Update is called once per frame
    void Update()
    {
        if(!ballonControllerScript.gameOver)
        {
            transform.Translate(Vector3.left * Time.deltaTime * speed, Space.World);
        }
        if(transform.position.x < leftBound)
        {
            Destroy(gameObject);
        }
        
    }
}
