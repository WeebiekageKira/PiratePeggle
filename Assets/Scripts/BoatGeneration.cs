using UnityEngine;

public class BoatGeneration : MonoBehaviour
{

    [SerializeField] private GameObject boat1;
    [SerializeField] private GameObject boat2;
    [SerializeField] private GameObject boat3;
    

    private float spawnCount;
    private float spawnHeight = -5.47f;
    private float xMin = -8;
    private float xMax = 10;
    public int max = 0;
    private float spawnCountCap = 3f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Boat.shipWreck += MinMax;
    }

    // Update is called once per frame
    void Update()
    {
        Generation();
        
    }

    void OnDisable()
    {
        Boat.shipWreck -= MinMax;
    }
    private void MinMax(int minus)
    {
        max -= minus;
    }

    void Generation()
    {
        spawnCount += Time.deltaTime;
        if (spawnCount >= spawnCountCap && max <= 10)
        {
            //for (int i = 0; i <= 2; i++) {
                GameObject randomBoat1 = Instantiate(boat1, new Vector3(Random.Range(xMin, xMax), spawnHeight, 1), Quaternion.identity);
                max += 1;
                spawnCount = 0;
          // }
            
        }
    }
}
