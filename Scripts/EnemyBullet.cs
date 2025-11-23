using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public Vector3 moveDirection;
    void Start()
    {
    }

    void Update()
    {
        //  if (moveDirection == Vector3.zero) return;

        transform.position += moveDirection * Time.deltaTime;
    }

    public void SetMoveDirection(Vector3 direction)
    {
        moveDirection = direction;
    }
}
