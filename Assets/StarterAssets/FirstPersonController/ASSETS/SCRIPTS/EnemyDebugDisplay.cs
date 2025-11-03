using UnityEngine;
using UnityEngine.AI;

public class EnemyDebugDisplay : MonoBehaviour
{
    [Header("Debug Settings")]
    public bool showDebugInfo = true;
    public Color normalColor = Color.green;
    public Color warningColor = Color.yellow;
    public Color errorColor = Color.red;

    private NavMeshAgent agent;
    private EnemyHealth health;
    private EnemyAI ai;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<EnemyHealth>();
        ai = GetComponent<EnemyAI>();
    }

    void OnDrawGizmos()
    {
        if (!showDebugInfo)
            return;

        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<EnemyHealth>();

        Color gizmoColor = normalColor;
        string status = "OK";

        // Verificar NavMesh
        if (agent != null && !agent.isOnNavMesh)
        {
            gizmoColor = errorColor;
            status = "OFF NAVMESH!";
        }
        // Verificar health
        else if (health == null)
        {
            gizmoColor = errorColor;
            status = "NO HEALTH!";
        }
        // Verificar si puede recibir daño (tiene collider no-trigger)
        else if (GetComponent<Collider>() == null)
        {
            gizmoColor = errorColor;
            status = "NO COLLIDER!";
        }
        else if (GetComponent<Collider>().isTrigger)
        {
            gizmoColor = warningColor;
            status = "TRIGGER!";
        }

        // Dibujar esfera de estado
        Gizmos.color = gizmoColor;
        Gizmos.DrawWireSphere(transform.position + Vector3.up * 2f, 0.5f);

        // Dibujar línea al jugador si existe
        if (ai != null && ai.target != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position + Vector3.up, ai.target.position + Vector3.up);
        }

        // Dibujar path del NavMesh
        if (agent != null && agent.hasPath)
        {
            Gizmos.color = Color.blue;
            Vector3[] corners = agent.path.corners;
            for (int i = 0; i < corners.Length - 1; i++)
            {
                Gizmos.DrawLine(corners[i], corners[i + 1]);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        // Info detallada cuando está seleccionado
        agent = GetComponent<NavMeshAgent>();

        if (agent != null)
        {
            // Rango de detección
            Gizmos.color = Color.yellow;
            if (ai != null)
                Gizmos.DrawWireSphere(transform.position, ai.lookRadius);

            // Rango de ataque
            Gizmos.color = Color.red;
            if (ai != null)
                Gizmos.DrawWireSphere(transform.position, ai.attackRange);
        }
    }
}