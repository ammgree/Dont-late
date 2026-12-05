using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundGenerator : MonoBehaviour
{
    public GameObject backgroundPrefab;
    public GameObject lastgroundPrefab;
    GameObject firstGround;
    GameObject secondGround;
    GameObject newGround;
    int groundCount = 0; // 땅이 3번 생성되면 끝나야 함.
    List<GameObject> activeBackground = new List<GameObject>();
    ObstacleGenerator obstacleGenerator;
    IEnumerator StopSpawnAfterDelay()
    {
        yield return new WaitForSeconds(5f);
        obstacleGenerator.StopSpawn();
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        firstGround = GameObject.Find("Background1");
        secondGround = GameObject.Find("Background2");
        activeBackground.Add(firstGround);
        activeBackground.Add(secondGround);
        obstacleGenerator = GameObject.Find("ObstacleGenerator").GetComponent<ObstacleGenerator>();
    }
    void SpawnAndUpdate()
    {
        groundCount++;
        
        // 1. 현재 가장 뒤에 있는 땅의 위치
        GameObject lastGround = activeBackground[activeBackground.Count -1];

        // 2. 새 땅 생성
        Vector3 spawnPos = new Vector3(0, 0, lastGround.transform.position.z + 300f);

        if (groundCount == 3)
        {
            newGround = Instantiate(lastgroundPrefab, spawnPos, Quaternion.identity);
            StartCoroutine(StopSpawnAfterDelay());
        }
        else if (groundCount < 3)
        {
            newGround = Instantiate(backgroundPrefab, spawnPos, Quaternion.identity);
        } 
        else
        {
            return;
        }
        

        // 3. 새 땅을 리스트에 추가
        activeBackground.Add(newGround);

        // 4. 첫째 땅 리스트에서 삭제
        GameObject expiredGround = activeBackground[0];
        activeBackground.RemoveAt(0);
        Destroy(expiredGround);
    }

    // Update is called once per frame
    void Update()
    {
        if (activeBackground.Count >= 2)
        {
            if (activeBackground[1].transform.position.z <= 40)
            {
                SpawnAndUpdate();
            }
        }
    }
}
