using UnityEngine;

public class ObstacleGenerator : MonoBehaviour
{
    public GameObject benchPrefab;
    public GameObject talkingPeople12;
    public GameObject talkingPeople23;
    public GameObject phonePrefab;
    public GameObject runningPrefab;
    float delta = 0;
    int benchRatio = 4;
    int talkingRatio = 6; 
    int phoneRatio = 0;
    int runningRatio = 0;
    float spawnTime = 1.8f;
    bool stopSpawn = false;

    public void SetParameter (int benchRatio, int talkingRatio, int phoneRatio, int runningRatio)
    {
        this.benchRatio = benchRatio;
        this.talkingRatio = talkingRatio;
        this.phoneRatio = phoneRatio;
        this.runningRatio = runningRatio;
    }

    public void setSpawnTime (float spawnTime)
    {
        this.spawnTime = spawnTime;
    }

    float[] lanes = { -8f, 0, 8f };
    public void StopSpawn()
    {
        stopSpawn = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (stopSpawn) return;

        int total = benchRatio + talkingRatio + phoneRatio + runningRatio;

        this.delta+= Time.deltaTime;
        if (this.delta > spawnTime)
        {
            this.delta = 0;

            int dice = Random.Range(1,total + 1);
            if (dice <= benchRatio)
            {
                // 벤치
                int lane = Random.Range(0,3);

                Instantiate(
                    benchPrefab,
                    new Vector3(lanes[lane], 0.5f, 80),
                    Quaternion.identity
                );
            }
            else if (dice <= benchRatio + talkingRatio)
            {
                // 대화하는 사람
                int r = Random.Range(0,2);
                if (r == 0)
                {
                    Instantiate(
                        talkingPeople12,
                        new Vector3(0, 0.5f, 80),
                        Quaternion.identity
                    );
                } 
                else
                {
                    Instantiate(
                        talkingPeople23,
                        new Vector3(0, 0.5f, 80),
                        Quaternion.identity
                    );
                }
            } else if (dice <= benchRatio + talkingRatio + phoneRatio)
            {
                // 폰보는 사람                
                Instantiate(
                    phonePrefab,
                    new Vector3(0, 1, 80),
                    Quaternion.identity
                );
            } else
            {
                // 달리는 사람
                Instantiate(
                    runningPrefab,
                    new Vector3(0, 1, 80),
                    Quaternion.identity
                );
            }
            
        }
        
    }
}
