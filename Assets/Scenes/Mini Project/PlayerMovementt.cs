using UnityEngine;

public class PlayerMovementt : MonoBehaviour
{
    public float speed = 5f; // Tốc độ di chuyển

    void Update()
    {
        // 1. Lấy tín hiệu từ bàn phím
        // Horizontal: Phím A/D hoặc Mũi tên Trái/Phải
        // Vertical: Phím W/S hoặc Mũi tên Lên/Xuống
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        // 2. Tính toán hướng di chuyển
        Vector3 moveDirection = new Vector3(moveX, 0, moveZ);

        // 3. Thực hiện di chuyển (dùng Translate)
        // Time.deltaTime giúp di chuyển mượt mà theo thời gian thực
        transform.Translate(moveDirection * speed * Time.deltaTime);
    }
}