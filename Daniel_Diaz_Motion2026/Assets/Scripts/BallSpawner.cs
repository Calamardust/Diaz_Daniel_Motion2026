using UnityEngine;
using UnityEngine.UIElements;

public class BallSpawner : MonoBehaviour
{
    public GameObject ballPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instantiate(ballPrefab, (transform.position + new Vector3(1, 0, 0)), transform.rotation); //spawns the ball, add movement to the cannon and a push to the ball later if nessesary
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
