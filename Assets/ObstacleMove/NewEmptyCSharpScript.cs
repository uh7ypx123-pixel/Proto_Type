using UnityEngine;

public class ObstacleMove : MonoBehaviour
{
    public float speed = 5f;

    void Update()
    {
        transform.Translate(Vector2.left * speed * Time.deltaTime);

        // 화면 왼쪽 밖으로 나가면 오브젝트 삭제
        if (transform.position.x < -10f)
        {
            Destroy(gameObject);
        }
    }
}
