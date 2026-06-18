using UnityEngine;
using TMPro; 
using UnityEngine.SceneManagement; 
using UnityEngine.Networking; // Thư viện bắt buộc để gọi API
using System.Collections; 

public class UIManager : MonoBehaviour
{
    public TMP_InputField usernameInput; 
    public static string GlobalUsername = ""; 

    // Địa chỉ API của Spring Boot (Đúng với Controller leaderboard cậu vừa tạo)
    private string apiUrl = "http://localhost:8080/api/leaderboard/login";

    public void OnSubmitButtonClicked()
    {
        string trimmedName = usernameInput.text.Trim();

        if (!string.IsNullOrEmpty(trimmedName))
        {
            // Bắt đầu luồng chạy ngầm để gửi tên sang Spring Boot
            StartCoroutine(SendLoginRequest(trimmedName));
        }
        else
        {
            Debug.LogWarning("Cậu chưa nhập tên!");
        }
    }

    IEnumerator SendLoginRequest(string username)
    {
        // Gắn tên người dùng vào đuôi URL
        string requestUrl = apiUrl + "?username=" + UnityWebRequest.EscapeURL(username);

        // Gửi Request POST sang Spring Boot
        using (UnityWebRequest www = UnityWebRequest.PostWwwForm(requestUrl, ""))
        {
            // Chờ Spring Boot trả lời
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success)
            {
                // Nếu Server báo 200 OK -> Lưu tên vào biến tĩnh và cho phép vào game
                GlobalUsername = username;
                Debug.Log("Server phản hồi: " + www.downloadHandler.text);
                
                SceneManager.LoadScene("Flappy Bird");
            }
            else if (www.responseCode == 409)
            {
                // Server báo lỗi 409 -> Tên đã tồn tại
                Debug.LogError("Lỗi: Tên này đã có người xài. Vui lòng chọn tên khác!");
            }
            else
            {
                // Lỗi không bật Server hoặc sai cổng
                Debug.LogError("Lỗi kết nối Server: " + www.error);
            }
        }
    }
}