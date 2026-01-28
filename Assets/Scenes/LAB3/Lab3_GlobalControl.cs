using UnityEngine;

public class Lab3_GlobalControl : MonoBehaviour
{
    // Biến để lưu trạng thái hiện tại (để biết đang Mute hay chưa)
    private bool isMuted = false;
    private bool isPaused = false;

    void Update()
    {
        // --- CHỨC NĂNG 1: MUTE / UNMUTE (Phím M) ---
        if (Input.GetKeyDown(KeyCode.M))
        {
            isMuted = !isMuted; // Đảo ngược trạng thái (Đang bật -> Tắt, Đang tắt -> Bật)

            if (isMuted)
            {
                // AudioListener.volume nhận giá trị từ 0.0f (tắt) đến 1.0f (max)
                AudioListener.volume = 0;
                Debug.Log("Đã tắt tiếng toàn bộ (Mute)");
            }
            else
            {
                AudioListener.volume = 1;
                Debug.Log("Đã bật tiếng lại (Unmute)");
            }
        }

        // --- CHỨC NĂNG 2: PAUSE / RESUME (Phím P) ---
        if (Input.GetKeyDown(KeyCode.P))
        {
            isPaused = !isPaused; // Đảo ngược trạng thái

            // AudioListener.pause = true sẽ dừng mọi âm thanh đang phát
            AudioListener.pause = isPaused;

            if (isPaused)
                Debug.Log("Đã tạm dừng âm thanh (Pause Global)");
            else
                Debug.Log("Đã tiếp tục phát âm thanh (Resume Global)");
        }
    }
}