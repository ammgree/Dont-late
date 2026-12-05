using UnityEngine;

public class ObstacleController : MonoBehaviour
{
    private GameObject background;
    private GameObject player;
    public float speed = 30f;
    public float respawnZ = -100f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.background = GameObject.FindWithTag("Background");
        this.player = GameObject.Find("Player");
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(0,0,- speed*Time.deltaTime);

        if (transform.position.z < respawnZ)
        {
            Destroy(gameObject);
        }
    }
}
