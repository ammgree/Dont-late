using UnityEngine;

public class PhoneController : MonoBehaviour
{
    int lane = 1;
    float delta = 0;
    int[] nextLane;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        delta += Time.deltaTime;
        if (delta > 1.3f)
        {
            delta = 0;

            if (lane == 0)
            {
                // 왼쪽
                nextLane = new int[] { 0, 1 };
            } else if (lane == 1)
            {
                // 가운데
                nextLane = new int[] { 0, 1, 2 };
            } else
            {
                // 오른쪽 
                nextLane = new int[] { 1, 2 };
            }
            lane =nextLane[Random.Range(0, nextLane.Length)];
        }

        float[] lanePos = { -8f, 0, 8f };

        transform.position = Vector3.MoveTowards(
            transform.position,
            new Vector3(
                lanePos[lane], 
                transform.position.y, 
                transform.position.z
            ),
            5f * Time.deltaTime
        );
    }
}
