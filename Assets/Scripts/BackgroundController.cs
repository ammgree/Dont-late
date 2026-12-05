using UnityEngine;

public class BackgroundController : MonoBehaviour
{
    public float speed = 30f;
    GameObject player;
    PlayerController playerController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.player = GameObject.Find("Player");
        if (player != null)
        {
            playerController =player.GetComponent<PlayerController>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (playerController != null && playerController.isStunned)
        {
            // 플레이어가 기절 상태면 배경 멈추기
            return;
        }

        transform.Translate(0, 0, -speed * Time.deltaTime);
    }
}
