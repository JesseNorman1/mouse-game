using UnityEngine;

public class CheeseSpawnerScript : MonoBehaviour
{
    public GameObject cheese;
    public bool cheeseExists = false;
    public float yOffset = 2.5f;
    public float xOffset = 7.5f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!cheeseExists)
        {
            spawnCheese();
        }
    }

    void spawnCheese()
    {
        float leftmostPoint = transform.position.x - xOffset;
        float rightmostPoint = transform.position.x + xOffset;
        float lowestPoint = transform.position.y - yOffset;
        float highestPoint = transform.position.y + yOffset;

        Debug.Log("cheese spawned");
        Instantiate(cheese, new Vector3(Random.Range(leftmostPoint, rightmostPoint), Random.Range(lowestPoint, highestPoint), 0), transform.rotation);
        cheeseExists = true;
    }
}
