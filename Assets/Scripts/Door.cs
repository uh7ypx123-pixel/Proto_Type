using UnityEngine;

// 트리거로 설정된 Collider2D 필요. Player가 닿으면 다음 스테이지로 전환.
public class Door : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.LevelCleared();
        }
    }
}
