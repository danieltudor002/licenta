using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public static class SpawnPointGenerator
{
    public static List<Vector3> Generate(Vector3 center, float minRadius, float maxRadius, int count)
    {
        var points = new List<Vector3>();
        int attempts = 0;

        while (points.Count < count && attempts < count * 10)
        {
            attempts++;
            Vector2 randomCircle = Random.insideUnitCircle.normalized;
            float radius = Random.Range(minRadius, maxRadius);
            Vector3 candidate = center + new Vector3(randomCircle.x, 0f, randomCircle.y) * radius;

            if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, 3f, NavMesh.AllAreas))
                points.Add(hit.position);
        }

        return points;
    }
}