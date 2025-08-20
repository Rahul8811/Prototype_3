using UnityEngine;

public class BackgroundChallenge : MonoBehaviour
{
    public Vector3 startPos;
    public float repeatWidth;
    public float speed = 10f;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position; 
        repeatWidth = GetComponent<BoxCollider>().size.x /2;
        
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x < startPos.x - repeatWidth)
        {
            transform.position = startPos;
        }
        transform.Translate(Vector3.left * Time.deltaTime * speed);
    }
}
