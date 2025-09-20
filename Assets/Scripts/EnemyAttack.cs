using UnityEngine;
using UnityEngine.UIElements;

public class EnemyAttack : MonoBehaviour
{
    public Transform target; // Player tower target
    public GameObject bulletPrefab;
    public float fireRate = 1f;
    private float fireCountdown = 0f;

    [Header("Laser Settings")]
    public bool useLaser = false;
    public int damageOverTime = 30;
    public LineRenderer lineRenderer;
    public Transform[] firePoints; // Fire points for shooting


    private void OnEnable()
    {
        // Ensure to assign the player tower transform to the target
        target = PlayerTower.instance.transform;
        // Rotate towards player tower on Y-axis
        RotateTowardsPlayerTower();

        if (useLaser)
        {
            lineRenderer.enabled = false;
        }
    }

    /* void Update()
     {
         if (!GameManager.GameIsOver)
         {
             if (target == null)
             {
                 return;
             }

             if (useLaser)
             {
                 Laser();
             }
             else if (fireCountdown <= 0f)
             {
                 Shoot();
                 fireCountdown = 1f / fireRate;
             }

             fireCountdown -= Time.deltaTime;
         }
     }*/
    void Update()
    {
        /*if (target == null) return;
        
        // tower se distance check
        float distance = Vector3.Distance(transform.position, target.position);
        if (distance > 20f) // apni marzi ka attack range set karo
        {
            return; // abhi attack nahi karega
        }

        if (useLaser)
        {
            Laser();
        }
        else if (fireCountdown <= 0f)
        {
            Shoot();
            fireCountdown = 1f / fireRate;
        }
*/
        // fireCountdown -= Time.deltaTime;
        if (!GameManager.GameIsOver)
        {
            if (target == null)
            {
                return;
            }

            if (useLaser)
            {
                Laser();
            }
            else if (fireCountdown <= 0f)
            {
                Shoot();
                fireCountdown = 1f / fireRate;
            }

            fireCountdown -= Time.deltaTime;
        }
    }

    // EnemyMovement.cs
    void ReachEnd()
    {
        GetComponent<EnemyAttack>().enabled = true; // Attack abhi start hoga
        //this.enabled = false; // Movement stop kar do
    }



    void Shoot()
    {
        // Loop through each fire point and instantiate bullets
        foreach (Transform firePoint in firePoints)
        {
            GameObject bulletGO = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            Bullet bullet = bulletGO.GetComponent<Bullet>();

            if (bullet != null)
            {
                bullet.Seek(target);
                // Player tower say bullet say damage apply karo
                int bulletDamage = bullet.damage; // Maan lijiye bullet mein 'damage' variable hai
                if (PlayerTower.instance != null)
                {
                    PlayerTower.instance.TakeDamage(bulletDamage);
                }
            }
        }
    }

    void Laser()
    {
        // Check if target exists and activate laser effect
        if (target != null)
        {
            // Apply damage over time and slow effect
            PlayerTower.instance.TakeDamage(damageOverTime * Time.deltaTime);
            

            // Activate line renderer and effects
            if (!lineRenderer.enabled)
            {
                lineRenderer.enabled = true;
            }

            // Set positions for line renderer
            // Calculate average position for the laser end effect
            Vector3 averageTargetPosition = Vector3.zero;
            foreach (Transform firePoint in firePoints)
            {
                averageTargetPosition += firePoint.position;
            }
            averageTargetPosition /= firePoints.Length;

            lineRenderer.positionCount = firePoints.Length * 2;
            for (int i = 0; i < firePoints.Length; i++)
            {
                lineRenderer.SetPosition(i * 2, firePoints[i].position);
                lineRenderer.SetPosition(i * 2 + 1, target.position);
            }

            // Set impact effect position and rotation (you can add this if needed)
            // Vector3 dir = firePoints[0].position - target.position;
        }
        else
        {
            // Disable laser effects if no target
            lineRenderer.enabled = false;
        }
    }

    // Function to rotate enemy towards the player tower's Y-axis rotation
    void RotateTowardsPlayerTower()
    {
        Vector3 targetDirection = target.position - transform.position;
        targetDirection.y = 0; // Lock rotation to y-axis only
        Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
        transform.rotation = targetRotation;
        float scatterDistance = Random.Range(-5f, 5f);
        gameObject.transform.position = new Vector3(transform.position.x+scatterDistance, transform.position.y,transform.position.z);
       
    }
}
