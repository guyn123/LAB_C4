using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement; // Bắt buộc để chuyển cảnh

public class IntroManager : MonoBehaviour
{
    [Header("Cài đặt")]
    public VideoPlayer myVideoPlayer;   // Nơi gắn Main Camera
    public string gameSceneName = "Scene_Game"; // Tên scene muốn chuyển tới

    void Start()
    {
        // 1. Đăng ký sự kiện: Khi video chạy hết -> Gọi hàm OnVideoEnd
        myVideoPlayer.loopPointReached += OnVideoEnd;

        // 2. Bắt đầu phát video ngay lập tức khi vào game
        myVideoPlayer.Play();
    }

    // --- SỰ KIỆN 1: TỰ ĐỘNG CHUYỂN KHI HẾT PHIM ---
    void OnVideoEnd(VideoPlayer vp)
    {
        LoadGameplay();
    }

    // --- SỰ KIỆN 2: BẤM NÚT ĐỂ CHUYỂN NGAY ---
    // (Hàm này sẽ gắn vào nút Skip)
    public void SkipCutscene()
    {
        LoadGameplay();
    }

    // Hàm chung xử lý việc chuyển scene
    void LoadGameplay()
    {
        // Chuyển sang màn chơi chính
        SceneManager.LoadScene(gameSceneName);
    }
}