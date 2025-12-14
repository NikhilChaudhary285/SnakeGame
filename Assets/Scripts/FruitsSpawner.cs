using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FruitsSpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject[] FruitPrefabs;

    private int randomFruitIndex;

    private Queue<Vector3> PrevPositions = new Queue<Vector3>();

    // Variable to Check PrevPosition
    private Vector3 PrevPosition;

    private bool instantiatiationAllowed = true;

    [SerializeField]
    private float SpawningTime = 3.0f;

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(SpawnFruits());

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator SpawnFruits()
    {
        while (true)
        {
            float PositionX = Random.Range(-8.64f, 8.65f);
            float PositionY = Random.Range(-4.75f, 4.76f);
            Vector3 randomPosition = new Vector3(PositionX, PositionY, 0);

            if(PrevPositions.Count < 4)
            {
                // Putting PrevPosition in Queue
                PrevPositions.Enqueue(randomPosition);
            }
            else
            {
                foreach(Vector3 PrevPosition in PrevPositions)
                {
                    if(PrevPosition == randomPosition)
                    {
                        instantiatiationAllowed = false;
                        break;
                    }
                    else
                    {
                        instantiatiationAllowed = true;
                    }
                }

            }

            if(instantiatiationAllowed == false)
            {
                continue;
            }
            else
            {
                PrevPositions.Dequeue();
                PrevPositions.Enqueue(randomPosition);
            }


            randomFruitIndex = Random.Range(0, FruitPrefabs.Length);
            Instantiate(FruitPrefabs[randomFruitIndex], randomPosition, Quaternion.identity);
            yield return new WaitForSeconds(SpawningTime);

        }
    }
}
