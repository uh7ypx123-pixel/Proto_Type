using UnityEngine;
using UnityEngine.SceneManagement;

// 빈 GameObject에 붙이고, 씬 어디서든 GameManager.Instance로 접근합니다.
// Build Settings에 씬을 순서대로 등록하세요: 0=MainMenu(선택), 1=Level1, 2=Level2, 3=Level3, 4=WinScreen(선택)
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("씬 이름 (Build Settings에 등록된 이름과 동일하게)")]
    public string[] levelSceneNames = { "Level1", "Level2", "Level3" };
    public string winSceneName = "WinScreen";

    [Header("게임 상태")]
    public int currentLevelIndex = 0; // 0-based

    private GameObject player;
    private Transform spawnPoint;

    void Awake()
    {
        // 싱글톤 + 씬 전환에도 유지
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 씬이 바뀔 때마다 플레이어와 스폰 지점을 다시 찾음
        player = GameObject.FindGameObjectWithTag("Player");
        GameObject spawnObj = GameObject.FindGameObjectWithTag("Respawn");
        if (spawnObj != null) spawnPoint = spawnObj.transform;
    }

    // 플레이어가 장애물에 맞았을 때 호출
    public void PlayerHit()
    {
        if (player == null || spawnPoint == null) return;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        player.transform.position = spawnPoint.position;

        // 점프 도중 맞았을 수도 있으니, 점프 횟수도 강제로 초기화
        PlayerController pc = player.GetComponent<PlayerController>();
        if (pc != null) pc.ResetJumpCount();
    }

    // 단계 끝 도착 시 호출 (LevelExit에서 호출)
    public void LevelCleared()
    {
        currentLevelIndex++;

        if (currentLevelIndex >= levelSceneNames.Length)
        {
            // 3단계까지 모두 클리어 -> 최종 목표 달성
            Debug.Log("모든 단계 클리어! 게임 완료");
            if (!string.IsNullOrEmpty(winSceneName))
            {
                SceneManager.LoadScene(winSceneName);
            }
        }
        else
        {
            SceneManager.LoadScene(levelSceneNames[currentLevelIndex]);
        }
    }
}