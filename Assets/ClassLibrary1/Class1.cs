using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Avoider : MonoBehaviour
{
    [Header("Avoid Settings")]
    public Transform avoidee;                         // Object to avoid
    public float avoidRange = 5f;                     // Minimum allowed distance to avoidee
    public float speed = 3.5f;                        // NavMeshAgent speed

    [Header("Visualization")]
    public bool showGizmos = true;                    // Toggle debug gizmos
    public float poissonCellSize = 1f;
    public UnityEngine.Vector2 poissonAreaSize = new UnityEngine.Vector2(10, 10);

    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (avoidee == null)
        {
            UnityEngine.Debug.LogWarning($"{name} Avoider: Please assign an object to avoid.");
        }
    }

    void Update()
    {
        if (avoidee == null) return;

        float distance = UnityEngine.Vector3.Distance(transform.position, avoidee.position);
        if (distance <= avoidRange)
        {
            List<UnityEngine.Vector3> candidateSpots = FindHidingSpots();
            if (candidateSpots.Count > 0)
            {
                UnityEngine.Vector3 closestSpot = GetClosestPoint(candidateSpots);
                agent.speed = speed;
                agent.SetDestination(closestSpot);
            }
        }
    }

    List<UnityEngine.Vector3> FindHidingSpots()
    {
        List<UnityEngine.Vector3> candidates = new List<UnityEngine.Vector3>();
        PoissonDiscSampler sampler = new PoissonDiscSampler(poissonAreaSize.x, poissonAreaSize.y, poissonCellSize);

        foreach (UnityEngine.Vector2 sample in sampler.Samples())
        {
            UnityEngine.Vector3 worldPoint = new UnityEngine.Vector3(sample.x, transform.position.y, sample.y) + transform.position;

            if (!CanSeePoint(avoidee.position, worldPoint))
            {
                candidates.Add(worldPoint);
            }

            if (showGizmos)
            {
                UnityEngine.Debug.DrawLine(transform.position, worldPoint, CanSeePoint(avoidee.position, worldPoint) ? UnityEngine.Color.red : UnityEngine.Color.green);
            }
        }

        return candidates;
    }

    bool CanSeePoint(UnityEngine.Vector3 from, UnityEngine.Vector3 to)
    {
        UnityEngine.Vector3 direction = to - from;
        if (Physics.Raycast(from, direction, out RaycastHit hit, direction.magnitude))
        {
            return hit.transform == avoidee;
        }
        return false;
    }

    UnityEngine.Vector3 GetClosestPoint(List<UnityEngine.Vector3> points)
    {
        UnityEngine.Vector3 closest = points[0];
        float minDist = UnityEngine.Vector3.Distance(transform.position, closest);

        foreach (UnityEngine.Vector3 p in points)
        {
            float dist = UnityEngine.Vector3.Distance(transform.position, p);
            if (dist < minDist)
            {
                closest = p;
                minDist = dist;
            }
        }

        return closest;
    }

    void OnDrawGizmos()
    {
        if (!showGizmos) return;

        UnityEngine.Gizmos.color = UnityEngine.Color.yellow;
        UnityEngine.Gizmos.DrawWireSphere(transform.position, avoidRange);
    }
}

// Poisson-disc sampler fully using UnityEngine.Random
public class PoissonDiscSampler
{
    private readonly float radius;
    private readonly int width;
    private readonly int height;
    private readonly float cellSize;
    private readonly List<UnityEngine.Vector2> samples;

    public PoissonDiscSampler(float width, float height, float radius)
    {
        this.width = Mathf.CeilToInt(width);
        this.height = Mathf.CeilToInt(height);
        this.radius = radius;
        this.cellSize = radius / Mathf.Sqrt(2);
        this.samples = new List<UnityEngine.Vector2>();
    }

    public IEnumerable<UnityEngine.Vector2> Samples()
    {
        // Generate 100 random points using UnityEngine.Random
        for (int i = 0; i < 100; i++)
        {
            samples.Add(new UnityEngine.Vector2(
                UnityEngine.Random.Range(0f, width),
                UnityEngine.Random.Range(0f, height)
            ));
        }
        return samples;
    }
}