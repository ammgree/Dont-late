using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    int lane = 1; // 0=왼쪽, 1=가운데, 2=오른쪽
    float[] lanePos = { -8f, 0f, 8f};
    public bool isStunned = false;
    GameObject director;
    Animator animator;
    public AudioClip[] footstepSounds;
    AudioSource footstepSource;
    float footstepTimer = 0f;
    int footstepIndex = 0;

    void OnTriggerEnter(Collider other)
    {
        if (isStunned) return;
        if (other.CompareTag("Obstacle"))
        {
            GetComponent<AudioSource>().Play();
            GetComponent<ParticleSystem>().Play();
            StartCoroutine(Stun());
        }
        else if (other.CompareTag("Ticket"))
        {
            // 카드 찍는 곳과 부딪히면 성공
            director.GetComponent<GameDirector>().gameSuccess();
        }
    }

    IEnumerator Stun()
    {
        isStunned = true;
        animator.SetBool("isHit", true);
        director.GetComponent<GameDirector>().playerStunned();
        yield return new WaitForSeconds(2f);
        animator.SetBool("isHit", false);
        isStunned = false;
    }
    void Start()
    {
        director = GameObject.Find("GameDirector");
        animator = GetComponentInChildren<Animator>();
        footstepSource = GetComponents<AudioSource>()[1];
    }

    // Update is called once per frame
    void Update()
    {
        if (isStunned) 
        {
            return;
        }
         // 발소리
        footstepTimer += Time.deltaTime;
        if (footstepTimer >= 0.4f)
        {
            footstepSource.PlayOneShot(footstepSounds[footstepIndex]);
            footstepIndex++;
            if(footstepIndex >= footstepSounds.Length)
            {
                footstepIndex = 0;
            }
            footstepTimer = 0f;
        }

        // 왼쪽 화살표가 눌렸을 때
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            lane--;
            if (lane < 0)
            {
                lane = 0;
            }
        }

        // 오른쪽 화살표가 눌렸을 때
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            lane++;
            if (lane > 2)
            {
                lane = 2;
            }
        }

        transform.position = new Vector3(lanePos[lane], transform.position.y, transform.position.z);
    }
}
