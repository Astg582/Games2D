using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class AgentDiagnostic : MonoBehaviour
{
    private NavMeshAgent agent;
    private Vector3 target;
    private bool destinationSet;
    private bool reachedDestination;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (agent == null)
        {
            Debug.LogError("[AgentDiagnostic] Нет NavMeshAgent!");
            return;
        }

        Debug.Log("[AgentDiagnostic] agent.enabled = " + agent.enabled);
        Debug.Log("[AgentDiagnostic] agent.speed = " + agent.speed);
        Debug.Log("[AgentDiagnostic] isOnNavMesh = " + agent.isOnNavMesh);

        if (!agent.isOnNavMesh)
        {
            Debug.LogError("[AgentDiagnostic] Агент НЕ на запечённом NavMesh. Переместите объект на поверхность NavMesh или перепроверьте Bake.");
            return;
        }

        // Устанавливаем цель в 10 метров вправо
        target = transform.position + Vector3.right * 10f;
        if (agent.SetDestination(target))
        {
            destinationSet = true;
            reachedDestination = false;
            Debug.Log($"[AgentDiagnostic] Установлена цель: {target}");
        }
        else
        {
            Debug.LogError("[AgentDiagnostic] Не удалось установить цель!");
        }
    }

    private void Update()
    {
        if (agent == null || !destinationSet) return;

        // Логируем состояние 1 раз в секунду (60 кадров)
        if (Time.frameCount % 60 == 0)
        {
            Debug.Log($"[AgentDiagnostic] hasPath={agent.hasPath}, pathPending={agent.pathPending}, pathStatus={agent.pathStatus}, remainingDistance={agent.remainingDistance:F2}");
        }

        if (!agent.pathPending)
        {
            // Проверяем достижение цели с учётом остановочного расстояния
            if (!reachedDestination && agent.remainingDistance <= agent.stoppingDistance)
            {
                // Убедимся, что агент стоит (velocity близко к нулю)
                if (!agent.hasPath || agent.velocity.sqrMagnitude < 0.01f)
                {
                    reachedDestination = true;
                    destinationSet = false;
                    Debug.Log("[AgentDiagnostic] Агент достиг цели.");
                }
            }
        }

        // Рисуем путь агента в сцене
        if (agent.hasPath)
        {
            var path = agent.path;
            for (int i = 0; i < path.corners.Length - 1; i++)
            {
                Debug.DrawLine(path.corners[i], path.corners[i + 1], Color.cyan);
            }
        }
    }
}
