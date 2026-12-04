
using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Original Patrol Points")]
    public Transform pointA;
    public Transform pointB;

    [Header("Extended Patrol Route")]
    public Transform[] patrolPoints;

    [Header("Movement")]
    public float speed = 2f;
    public float rotationSpeed = 5f;

    private Transform[] route;
    private int currentPoint = 0;
    private float originalHeight;

    private void Start()
    {
        originalHeight = transform.position.y;

        if (patrolPoints != null &&
            patrolPoints.Length >= 2)
        {
            route = patrolPoints;
        }
        else
        {
            route = new Transform[]
            {
                pointB, pointA
            };
        }
    }

    private void Update()
    {
        if (route == null || route.Length == 0)
            return;

        if (route[currentPoint] == null)
        {
            currentPoint =
                (currentPoint + 1) % route.Length;

            return;
        }

        Vector3 targetPosition =
            route[currentPoint].position;

        targetPosition.y = originalHeight;

        Vector3 direction =
            targetPosition - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(
            transform.position,
            targetPosition) < 0.1f)
        {
            currentPoint =
                (currentPoint + 1) % route.Length;
        }
    }
}
