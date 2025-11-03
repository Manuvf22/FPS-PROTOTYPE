using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Audio;

public class EnemyAI : MonoBehaviour
{
    [Header("AI Settings")]
    public float lookRadius = 15f;
    public float attackRange = 2f;
    public float attackCooldown = 1.5f;
    public int attackDamage = 10;

    [Header("References")]
    public Transform target;
    public NavMeshAgent agent;

    private float nextAttackTime = 0f;
    private bool isInitialized = false;
    public AudioSource audioSource;
    public AudioClip soundShoot;
    void Start()
    {
        InitializeEnemy();
    }

    void InitializeEnemy()
    {
        // Buscar al jugador
        if (target == null)
        {
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
            {
                target = player.transform;
            }
            else
            {
                Debug.LogWarning("Player not found! Make sure player has 'Player' tag");
            }
        }

        // Obtener NavMeshAgent
        if (agent == null)
        {
            agent = GetComponent<NavMeshAgent>();
        }

        // Verificar que está en el NavMesh
        if (agent != null && !agent.isOnNavMesh)
        {
            Debug.LogWarning("Enemy " + gameObject.name + " is NOT on NavMesh! Position: " + transform.position);

            // Intentar colocarlo en el NavMesh más cercano
            NavMeshHit hit;
            if (NavMesh.SamplePosition(transform.position, out hit, 10f, NavMesh.AllAreas))
            {
                transform.position = hit.position;
                Debug.Log("Enemy repositioned to NavMesh at: " + hit.position);
            }
            else
            {
                Debug.LogError("Could not place enemy on NavMesh! Destroying...");
                Destroy(gameObject);
                return;
            }
        }

        if (agent != null && target != null)
        {
            isInitialized = true;
        }
    }

    void Update()
    {
        if (!isInitialized || target == null || agent == null || !agent.isOnNavMesh)
        {
            return;
        }

        float distance = Vector3.Distance(target.position, transform.position);

        // Si el jugador está en rango, perseguir
        if (distance <= lookRadius)
        {

            if (audioSource != null && soundShoot != null)
            {
                audioSource.PlayOneShot(soundShoot);
            }

            agent.SetDestination(target.position);

            // Si está en rango de ataque
            if (distance <= attackRange)
            {
                // Detener movimiento para atacar
                agent.isStopped = true;

                // Mirar al jugador
                Vector3 direction = (target.position - transform.position).normalized;
                Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
                transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);

                // Atacar
                if (Time.time >= nextAttackTime)
                {
                    Attack();
                    nextAttackTime = Time.time + attackCooldown;
                }
            }
            else
            {
                agent.isStopped = false;
            }
        }
    }

    void Attack()
    {
        PlayerHealth playerHealth = target.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(attackDamage);
            Debug.Log("Enemy attacked player!");
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, lookRadius);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}