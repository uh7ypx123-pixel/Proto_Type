using UnityEngine;

// pointA, pointB 사이를 왕복하는 장애물. Collider2D(Trigger 아님) 필요.
// 플레이어와 부딪히면 GameManager를 통해 리스폰 처리.
public class MovingObstacle : MonoBehaviour
{
    [Header("이동 경로")]
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;

    private Vector3 target;

    void Start()
    {
        if (pointA != null) transform.position = pointA.position;
        target = pointB != null ? pointB.position : transform.position;
    }

    void Update()
    {
        if (pointA == null || pointB == null) return;

        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        if (Vector3.Distance(transform.position, target) < 0.05f)
        {
            target = target == pointA.position ? pointB.position : pointA.position;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameManager.Instance.PlayerHit();
        }
    }

    void OnDrawGizmos()
    {
        if (pointA != null && pointB != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(pointA.position, pointB.position);
        }
    }
}