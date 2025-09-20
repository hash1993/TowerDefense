/*using UnityEngine;

[RequireComponent(typeof(Enemy))]
public class EnemyMovement : MonoBehaviour
{
    private Transform target;
    private int wavepointIndex = 0;
    private Enemy enemy;
    private EnemyAttack enemyAttack;
    private Transform cachedTransform;
    private bool isMoving = true;
    private float distanceToWaypointThreshold = 0.4f; // Adjust this threshold as needed

    void Start()
    {
        cachedTransform = transform; // Cache the transform reference
        enemy = GetComponent<Enemy>();
        enemyAttack = GetComponent<EnemyAttack>();
        enemyAttack.enabled = false; // Disable attack script initially

        // Set target to the first waypoint position
        SetInitialTarget();
    }

    void SetInitialTarget()
    {
        if (Waypoints.points.Length > 0)
        {
            target = Waypoints.points[0];
            FaceTarget(target.position); // Face towards the first waypoint initially
        }
        else
        {
            Debug.LogError("Waypoints are not set!");
            enabled = false; // Disable the script if waypoints are not set
        }
    }

    void Update()
    {
        if (isMoving && target != null)
        {
            MoveTowardsTarget();
        }
    }

    void MoveTowardsTarget()
    {
        if (target == null)
        {
            return;
        }

        Vector3 direction = target.position - cachedTransform.position;

        // Check if close to the target waypoint
        if (direction.magnitude <= distanceToWaypointThreshold)
        {
            GetNextWaypoint();
            return;
        }

        // Rotate towards the target waypoint
        FaceTarget(target.position);

        // Normalize direction to avoid zero vector issues
        if (direction.magnitude > 0.001f)
        {
            direction.Normalize();
        }

        // Move forward
        cachedTransform.Translate(direction * enemy.speed * Time.deltaTime, Space.World);
    }


    void GetNextWaypoint()
    {
        wavepointIndex++;
        if (wavepointIndex >= Waypoints.points.Length)
        {
            StartAttacking();
        }
        else
        {
            target = Waypoints.points[wavepointIndex];
        }
    }

    void StartAttacking()
    {
        isMoving = false; // Stop moving when attacking
        enemyAttack.enabled = true; // Enable the attack script
    }

    void FaceTarget(Vector3 targetPosition)
    {
        Vector3 direction = targetPosition - cachedTransform.position;
        direction.y = 0f; // Keep the rotation only in the horizontal plane
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        cachedTransform.rotation = Quaternion.RotateTowards(cachedTransform.rotation, targetRotation, Mathf.Infinity);
    }
}
*/
using UnityEngine;

[RequireComponent(typeof(Enemy))]
public class EnemyMovement : MonoBehaviour
{
    private Transform[] currentPath;
    private int waypointIndex = 0;
    private Transform target;
    private Enemy enemy;
    private EnemyAttack enemyAttack;
    private Transform cachedTransform;
    private bool isMoving = true;
    private float distanceToWaypointThreshold = 0.4f;

    void Start()
    {
        cachedTransform = transform;
        enemy = GetComponent<Enemy>();
        enemyAttack = GetComponent<EnemyAttack>();
        enemyAttack.enabled = false; // attack tab enable hoga jab last point pe pohanchega
    }

    void Update()
    {
        if (!isMoving || target == null) return;

        MoveTowardsTarget();
    }

    void MoveTowardsTarget()
    {
        // Move enemy towards target
        cachedTransform.position = Vector3.MoveTowards(
            cachedTransform.position,
            target.position,
            enemy.speed * Time.deltaTime
        );

        // Rotate enemy towards target
        FaceTarget(target.position);

        // Agar target ke paas aa gaya toh next waypoint le
        float distance = Vector3.Distance(cachedTransform.position, target.position);
        if (distance <= distanceToWaypointThreshold)
        {
            GetNextWaypoint();
        }
    }

    void GetNextWaypoint()
    {
        waypointIndex++;
        if (waypointIndex >= currentPath.Length)
        {
            // Stop moving and start attack
            StartAttacking();
            return;
        }
        target = currentPath[waypointIndex];
    }


    public void SetPath(int pathIndex)
    {
        if (Waypoints.paths != null && pathIndex < Waypoints.paths.Length)
        {
            currentPath = Waypoints.paths[pathIndex];
            waypointIndex = 0;
            target = currentPath[0];
        }
    }

    void StartAttacking()
    {
        isMoving = false;              // stop moving
        enemyAttack.enabled = true;    // enable attack behaviour
    }

    void FaceTarget(Vector3 targetPosition)
    {
        Vector3 direction = targetPosition - cachedTransform.position;
        direction.y = 0f; // Only rotate on Y
        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            cachedTransform.rotation = Quaternion.RotateTowards(
                cachedTransform.rotation,
                targetRotation,
                720f * Time.deltaTime // smooth rotation speed
            );
        }
    }
}
