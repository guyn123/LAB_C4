using UnityEngine;

public class Lab1_AudioControl : MonoBehaviour
{
    // Biến để chứa AudioSource
    public AudioSource myAudioSource;

    void Start()
    {
        // Nếu chưa gán AudioSource thủ công, code sẽ tự tìm component trên cùng object
        if (myAudioSource == null)
        {
            myAudioSource = GetComponent<AudioSource>();
        }
    }

    void Update()
    {
        // Yêu cầu: Nhấn Space để Play
        if (Input.GetKeyDown(KeyCode.Space))
        {
            myAudioSource.Play();
            Debug.Log("Đang phát nhạc (Play)");
        }

        // Yêu cầu: Nhấn S để Stop
        if (Input.GetKeyDown(KeyCode.S))
        {
            myAudioSource.Stop();
            Debug.Log("Đã dừng nhạc (Stop)");
        }
    }
}