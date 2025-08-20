using UnityEngine;

public class SpawnManagerChallenge : MonoBehaviour
{

    public GameObject[] ballonPrefabs;
    public float spawnRangeX = 30;
    public float spawnRangeY = 5;

    public float startDelay = 2;
    public float spawnInterval = 1.5f;

    private BallonController ballonControllerScript;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("SpawnRandomBallon", startDelay, spawnInterval);
        ballonControllerScript = GameObject.Find("Player").GetComponent<BallonController>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void SpawnRandomBallon()
    {
        int ballonIndex = Random.Range(0, ballonPrefabs.Length);
        Vector3 spawnPos = new Vector3(30f, Random.Range(spawnRangeY, spawnRangeY), 0);
        
        if (!ballonControllerScript.gameOver)
        {
            //spawn ballon at random position
            Instantiate(ballonPrefabs[ballonIndex], spawnPos, ballonPrefabs[ballonIndex].transform.rotation);
        }
    }
}
