using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking; // Thêm thư viện gọi API
using System.Collections;     // Thêm thư viện chạy Coroutine ngầm
using UnityEngine.SceneManagement;
[DefaultExecutionOrder(-1)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private Player player;
    [SerializeField] private Spawner spawner;
    [SerializeField] private Text scoreText;
    [SerializeField] private GameObject playButton;
    [SerializeField] private GameObject gameOver;

    public int score { get; private set; } = 0;

    // Địa chỉ API lưu điểm của Spring Boot
    private string submitScoreUrl = "http://localhost:8080/api/leaderboard/submit";

    // Khuôn đóng gói dữ liệu JSON
    [System.Serializable]
    public class ScorePayload
    {
        public string username;
        public int score;
    }

    private void Awake()
    {
        if (Instance != null) {
            DestroyImmediate(gameObject);
        } else {
            Instance = this;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) {
            Instance = null;
        }
    }

    private void Start()
    {
        Pause();
    }

    public void Pause()
    {
        Time.timeScale = 0f;
        player.enabled = false;
    }

    public void Play()
    {
        score = 0;
        scoreText.text = score.ToString();

        playButton.SetActive(false);
        gameOver.SetActive(false);

        Time.timeScale = 1f;
        player.enabled = true;

        Pipes[] pipes = FindObjectsByType<Pipes>(FindObjectsSortMode.None);

        for (int i = 0; i < pipes.Length; i++) {
            Destroy(pipes[i].gameObject);
        }
    }

    public void GameOver()
{
    playButton.SetActive(true);
    gameOver.SetActive(true);

    Debug.Log("Game Over! Đang gửi điểm lên Server...");
    
    // 2. Thay vì chỉ chạy Coroutine, hãy gọi một hàm mới để xử lý việc chuyển scene sau khi gửi xong
    StartCoroutine(SaveScoreAndSwitchScene(UIManager.GlobalUsername, score));

    Pause();
}
private IEnumerator SaveScoreAndSwitchScene(string username, int scoreToSave)
{
    // Gọi Coroutine gửi điểm cũ, đợi nó chạy xong mới làm bước tiếp theo
    yield return StartCoroutine(SendScoreRequest(username, scoreToSave));

    // Sau khi gửi điểm xong (dù thành công hay thất bại), chuyển sang Scene LeaderBoard
    Debug.Log("Đã gửi xong, chuẩn bị chuyển sang màn hình bảng xếp hạng...");
    SceneManager.LoadScene("LeaderBoard"); 
}

    public void IncreaseScore()
    {
        score++;
        scoreText.text = score.ToString();
    }

    // --- CODE MỚI: Luồng ngầm xử lý gửi JSON ---
    private IEnumerator SendScoreRequest(string username, int scoreToSave)
    {
        // Chặn lỗi nếu test trực tiếp ở màn hình game mà chưa qua màn hình đăng nhập
        if (string.IsNullOrEmpty(username)) 
        {
            Debug.LogWarning("Không có tên người chơi. Hủy gửi điểm.");
            yield break;
        }

        ScorePayload payload = new ScorePayload { username = username, score = scoreToSave };
        string jsonData = JsonUtility.ToJson(payload);

        using (UnityWebRequest www = new UnityWebRequest(submitScoreUrl, "POST"))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonData);
            www.uploadHandler = new UploadHandlerRaw(bodyRaw);
            www.downloadHandler = new DownloadHandlerBuffer();
            
            www.SetRequestHeader("Content-Type", "application/json");

            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("Cập nhật điểm thành công: " + www.downloadHandler.text);
            }
            else
            {
                Debug.LogError("Lỗi lưu điểm: " + www.error);
            }
        }
    }
}