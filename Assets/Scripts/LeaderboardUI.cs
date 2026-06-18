using UnityEngine;
using TMPro; 
using UnityEngine.Networking;
using UnityEngine.SceneManagement; // Thêm thư viện để chuyển Scene
using System.Collections;
using System.Collections.Generic;

public class LeaderboardUI : MonoBehaviour
{
    public GameObject itemPrefab; 
    public Transform container;   
    private string apiUrl = "http://localhost:8080/api/leaderboard/top";

    [System.Serializable]
    public class LeaderboardItem {
        public string username;
        public int score;
    }

    private void OnEnable() 
    {
        if (container == null) container = this.transform;
        StartCoroutine(FetchLeaderboard());
    }

    // --- CÁC HÀM XỬ LÝ NÚT BẤM ---
    public void RetryGame()
    {
        Time.timeScale = 1f; // Đảm bảo thời gian chạy lại
        SceneManager.LoadScene("Flappy Bird"); // Tên scene game của cậu
    }

    public void QuitGame()
    {
        Debug.Log("Đang thoát game...");
        Application.Quit();
    }
    // ----------------------------

    IEnumerator FetchLeaderboard()
    {
        using (UnityWebRequest www = UnityWebRequest.Get(apiUrl))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success)
            {
                List<LeaderboardItem> data = JsonHelper.FromJson<LeaderboardItem>(www.downloadHandler.text);

                if (data != null && data.Count > 0)
                {
                    foreach (Transform child in container) {
                        Destroy(child.gameObject);
                    }

                    for (int i = 0; i < data.Count; i++)
                    {
                        GameObject obj = Instantiate(itemPrefab, container);
                        
                        TextMeshProUGUI rankTMP = obj.transform.Find("RankText")?.GetComponent<TextMeshProUGUI>();
                        TextMeshProUGUI nameTMP = obj.transform.Find("NameText")?.GetComponent<TextMeshProUGUI>();
                        TextMeshProUGUI scoreTMP = obj.transform.Find("ScoreText")?.GetComponent<TextMeshProUGUI>();

                        if (rankTMP != null && nameTMP != null && scoreTMP != null)
                        {
                            int rank = i + 1;
                            string rankSuffix = (rank == 1) ? "ST" : (rank == 2) ? "ND" : (rank == 3) ? "RD" : "TH";
                            
                            rankTMP.text = rank + rankSuffix;
                            nameTMP.text = data[i].username;
                            scoreTMP.text = data[i].score.ToString();
                        }
                    }
                }
            }
            else
            {
                Debug.LogError("Lỗi kết nối Server: " + www.error);
            }
        }
    }
}