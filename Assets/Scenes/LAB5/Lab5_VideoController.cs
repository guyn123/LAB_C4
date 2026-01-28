using UnityEngine;
using UnityEngine.Video; // BẮT BUỘC PHẢI CÓ DÒNG NÀY

public class Lab5_VideoController : MonoBehaviour
{
    public VideoPlayer myVideoPlayer;

    void Start()
    {
        // Tự động tìm component VideoPlayer trên cùng object nếu chưa gán
        if (myVideoPlayer == null)
        {
            myVideoPlayer = GetComponent<VideoPlayer>();
        }
    }

    void Update()
    {
        // Nhấn phím V để phát video
        if (Input.GetKeyDown(KeyCode.V))
        {
            if (myVideoPlayer.isPlaying)
            {
                // Nếu đang chạy thì dừng (hoặc tạm dừng tùy bạn)
                myVideoPlayer.Pause();
                Debug.Log("Video Paused");
            }
            else
            {
                // Nếu đang dừng thì phát
                myVideoPlayer.Play();
                Debug.Log("Video Playing");
            }
        }
    }
}