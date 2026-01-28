//using UnityEngine;
//using UnityEngine.Video; // Bắt buộc phải có dòng này

//public class Lab7_Controller : MonoBehaviour
//{
//    [Header("Gắn các thành phần vào đây")]
//    public VideoPlayer myPlayer;    // Kéo object GameController vào
//    public GameObject uiLoading;    // Kéo TxtLoading vào
//    public GameObject uiEnd;        // Kéo TxtEnd vào

//    void Start()
//    {
//        // 1. Cài đặt trạng thái ban đầu
//        uiLoading.SetActive(true);  // Hiện chữ Loading
//        uiEnd.SetActive(false);     // Ẩn chữ Hết phim

//        // 2. Đăng ký sự kiện (Lắng nghe)
//        // Khi tải xong video -> Gọi hàm OnPrepareCompleted
//        myPlayer.prepareCompleted += OnPrepareCompleted;

//        // Khi chạy hết video -> Gọi hàm OnLoopPointReached
//        myPlayer.loopPointReached += OnLoopPointReached;

//        // 3. Bắt đầu tải video vào RAM
//        myPlayer.Prepare();
//    }

//    // Sự kiện: Video đã tải xong
//    void OnPrepareCompleted(VideoPlayer source)
//    {
//        uiLoading.SetActive(false); // Tắt chữ Loading
//        source.Play();              // Bắt đầu phát
//        Debug.Log("Video đã sẵn sàng và đang chạy!");
//    }

//    // Sự kiện: Video đã kết thúc
//    void OnLoopPointReached(VideoPlayer source)
//    {
//        uiEnd.SetActive(true);      // Hiện chữ Hết phim
//        Debug.Log("Video đã kết thúc!");

//    }
//}

using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using System.Collections; // MỚI: Cần thư viện này để dùng Coroutine

public class Lab7_Controller : MonoBehaviour
{
    public VideoPlayer myPlayer;
    public GameObject uiLoading;
    public GameObject uiEnd;

    public string nextSceneName = "Level1";
    public float delayTime = 2.0f; // Thời gian chờ (2 giây)

    void Start()
    {
        // Cài đặt ban đầu
        uiLoading.SetActive(true);
        uiEnd.SetActive(false);

        myPlayer.prepareCompleted += OnPrepareCompleted;
        myPlayer.loopPointReached += OnLoopPointReached;

        myPlayer.Prepare();
    }

    void OnPrepareCompleted(VideoPlayer source)
    {
        uiLoading.SetActive(false);
        source.Play();
    }

    // Sự kiện: Khi video chạy xong
    void OnLoopPointReached(VideoPlayer source)
    {
        // Thay vì chuyển ngay, ta gọi hàm đếm ngược
        StartCoroutine(ShowEndUIAndLoadScene());
    }

    // MỚI: Hàm đếm ngược và chuyển cảnh
    IEnumerator ShowEndUIAndLoadScene()
    {
        // 1. Hiện chữ "Hết phim" lên
        uiEnd.SetActive(true);
        Debug.Log("Hết phim -> Đang hiện thông báo...");

        // 2. Chờ 2 giây (hoặc theo số giây bạn chỉnh)
        yield return new WaitForSeconds(delayTime);

        // 3. Sau khi chờ xong thì mới chuyển Scene
        Debug.Log("Đã chờ xong -> Chuyển Scene!");
        SceneManager.LoadScene(nextSceneName);
    }
}