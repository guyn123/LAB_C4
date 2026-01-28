using UnityEngine;
using UnityEngine.Video; // Bắt buộc

public class Lab7_VideoEvents : MonoBehaviour
{
    public VideoPlayer myVideoPlayer;
    public GameObject loadingUI; // Kéo object TxtLoading vào đây
    public GameObject endUI;     // Kéo object PanelEnd vào đây

    void Start()
    {
        // --- BƯỚC 1: Đăng ký sự kiện (Lắng nghe) ---

        // Khi video nạp xong dữ liệu -> Gọi hàm OnVideoPrepared
        myVideoPlayer.prepareCompleted += OnVideoPrepared;

        // Khi video chạy đến cuối (hoặc hết 1 vòng lặp) -> Gọi hàm OnVideoEnded
        myVideoPlayer.loopPointReached += OnVideoEnded;

        // --- BƯỚC 2: Thiết lập trạng thái đầu ---
        loadingUI.SetActive(true);  // Bật chữ Loading
        endUI.SetActive(false);     // Tắt bảng kết thúc

        // Yêu cầu VideoPlayer chuẩn bị (tải video vào RAM)
        myVideoPlayer.Prepare();
    }

    // Hàm xử lý: Khi video đã sẵn sàng (prepareCompleted)
    void OnVideoPrepared(VideoPlayer source)
    {
        loadingUI.SetActive(false); // Tắt chữ Loading đi
        source.Play();              // Bắt đầu phát video
        Debug.Log("Video đã tải xong và đang phát!");
    }

    // Hàm xử lý: Khi video kết thúc (loopPointReached)
    void OnVideoEnded(VideoPlayer source)
    {
        endUI.SetActive(true);      // Hiện bảng kết thúc lên
        Debug.Log("Video đã kết thúc!");

        // Nếu bạn muốn chuyển Scene thì dùng:
        // UnityEngine.SceneManagement.SceneManager.LoadScene("TenSceneTiepTheo");
    }
}