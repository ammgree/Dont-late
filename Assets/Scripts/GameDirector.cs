using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameDirector : MonoBehaviour
{
    float trainTime = 45f; // 지하철 도착까지 45초 걸림.
    public float distance = 0f; // 플레이어의 이동 거리
    float maxDistance = 1200f; // 카드 찍는 곳 위치
    float time = 0f; // 경과 시간
    public ObstacleGenerator generator;
    public BackgroundGenerator groundGenerator;
    public static int level = 1;
    bool isStunned = false;
    float stunTimer = 1f;
    GameObject trainText;
    GameObject slider;
    Slider sliderComp;
    GameObject isClearText;
    GameObject levelText;
    bool soundPlayed = false;
    enum GameState
    {
        Playing,
        Success,
        Fail,
        Finished
    }
    GameState state = GameState.Playing;
    public void gameSuccess()
    {
        // 카드찍는 곳과 플레이어가 부딪히면 성공
        state = GameState.Success;
    }
    public void playerStunned()
    {
        // 플레이어가 기절 상태
        isStunned = true;
        stunTimer = 2f;
    }
    void LoadNextLevel()
    {
        level++;
        if (level > 3)
        {
            isClearText.GetComponent<TextMeshProUGUI>().text = "게임 클리어";
            state = GameState.Finished;
            return;
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameScene");
    }
    IEnumerator SuccessRoutine()
    {
        // 게임 잠시 멈춤
        Time.timeScale = 0f;

        // UI로 성공 알려주기
        this.isClearText.GetComponent<TextMeshProUGUI>().text = "성공";

        // 3초 동안 성공 화면 보여주기
        yield return new WaitForSecondsRealtime(3f);

        // 다음 레벨로 넘어가기
        LoadNextLevel();
    }
    IEnumerator FailRoutine()
    {
        Time.timeScale = 0f;
        this.isClearText.GetComponent<TextMeshProUGUI>().text = "실패";
        yield return new WaitForSecondsRealtime(3f);
        // 다시 시작
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameScene");
    }
    IEnumerator ShowLevel()
    {
        levelText.GetComponent<TextMeshProUGUI>().text = $"LEVEL {level}";
        yield return new WaitForSeconds(2f);
        levelText.GetComponent<TextMeshProUGUI>().text = "";
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.trainText = GameObject.Find("TrainText");
        this.slider = GameObject.Find("Slider");
        this.sliderComp = this.slider.GetComponent<Slider>();
        this.isClearText = GameObject.Find("IsClearText");
        this.levelText = GameObject.Find("LevelText");
        GameObject obsGenerator = GameObject.Find("ObstacleGenerator");
        this.generator = obsGenerator.GetComponent<ObstacleGenerator>();
        GameObject gndGenerator = GameObject.Find("BackgroundGenerator");
        this.groundGenerator = gndGenerator.GetComponent<BackgroundGenerator>();

        if (level == 1)
        {
            generator.SetParameter(4,5,0,0);
        }
        else if (level == 2)
        {
            generator.SetParameter(2,3,5,0);
        }
        else if (level == 3)
        {
            generator.SetParameter(1,2,2,5);
        }
        StartCoroutine(ShowLevel());
    }
    // Update is called once per frame
    void Update()
    {
        // 게임 중이 아니라면
        if (state == GameState.Success)
        {
            state = GameState.Playing;
            StartCoroutine(SuccessRoutine());
        } 
        else if (state == GameState.Fail)
        {
            state = GameState.Playing;
            StartCoroutine(FailRoutine());
        }

        // 플레이어가 기절 상태라면
        if (isStunned)
        {
            stunTimer -= Time.deltaTime;
            if (stunTimer <= 0)
            {
                isStunned = false;
            }
        }

        this.time += Time.deltaTime;

        // 플레이어가 기절 상태가 아니고, 게임 중인 상태라면
        if (!isStunned && state == GameState.Playing)
        {
            // 거리 이동하기
            distance += 30f * Time.deltaTime;
        }
        
        // 열차 UI
        if (time < 13)
        {
            this.trainText.GetComponent<TextMeshProUGUI>().text = "출발";
        } else if (time < 20)
        {
            generator.setSpawnTime(1.3f);
        }
        else if (time < 30)
        {
            this.trainText.GetComponent<TextMeshProUGUI>().text = "곧 도착";
            generator.setSpawnTime(1f);
        } else if (time < 45)
        {
            if (!soundPlayed)
            {
                GetComponent<AudioSource>().Play();
                soundPlayed = true;
            }
            this.trainText.GetComponent<TextMeshProUGUI>().text = "접근 중";
            generator.setSpawnTime(1.8f);
        } else
        {   
            this.trainText.GetComponent<TextMeshProUGUI>().text = "도착";
        }

        // 슬라이더
        sliderComp.value = Mathf.Clamp01(distance/maxDistance);

        // 게임 종료 조건
        if (time >= trainTime && state == GameState.Playing)
        {
            state = GameState.Fail;
            StartCoroutine(FailRoutine());
        }
    }
}
