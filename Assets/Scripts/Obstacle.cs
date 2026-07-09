using UnityEngine;

// 움직이지 않는 고정 장애물. Collider2D(Trigger 아님) 필요.
public class Obstacle : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameManager.Instance.PlayerHit();
        }
    }
}