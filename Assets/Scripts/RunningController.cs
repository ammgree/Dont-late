using UnityEngine;

public class RunningController : MonoBehaviour
{
    int lane = 1;
    float delta = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        delta += Time.deltaTime;
        if (delta > 1f)
        {
            delta = 0;

            if (lane == 0)
            {
                lane = 1;
            } else if (lane == 2)
            {
                lane = 1;
            } else
            {
                lane = Random.Range(0,2) == 0 ? 0 : 2;
            }
        }

        float[] lanePos = { -8f, 0, 8f };

        transform.position = Vector3.MoveTowards(
            transform.position,
            new Vector3(
                lanePos[lane], 
                transform.position.y, 
                transform.position.z
            ),
            15f * Time.deltaTime
        );
    }
}
