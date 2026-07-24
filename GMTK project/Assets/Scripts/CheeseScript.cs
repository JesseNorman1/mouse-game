using UnityEngine;

public class CheeseScript : MonoBehaviour
{
    [SerializeField] CheeseSpawnerScript cheeseSpawner;
    [SerializeField] LogicScript logic;
    [SerializeField] private int scoreToAdd;

    void Awake()
    {
        cheeseSpawner = GameObject.Find("CheeseSpawner").GetComponent<CheeseSpawnerScript>();
        logic = GameObject.Find("LogicManager").GetComponent<LogicScript>();
    }
  
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void getCollected()
    {
        cheeseSpawner.cheeseExists = false;
        logic.addScore(scoreToAdd);
        Destroy(gameObject);
    }
}
