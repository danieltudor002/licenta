using UnityEngine;

public class TargetPredictor : MonoBehaviour
{
    [SerializeField] private float smoothing = 25f;

    private Vector3 lastPlayerPos;
    private Vector3 smoothedVelocity;
    private bool initialized;

    public void Initialize(Vector3 startPos)
    {
        lastPlayerPos = startPos;
        initialized = true;
    }

    public void Tick(Vector3 playerPos)
    {
        if (!initialized) 
        {
            Initialize(playerPos);
            return;
        }

        Vector3 rawVelocity = (playerPos - lastPlayerPos) / Time.deltaTime;
        float currentSmoothing = DifficultyManager.Instance != null ? DifficultyManager.Instance.EnemyAimSmoothing : smoothing;
        float blendFactor = 1f - Mathf.Exp(-currentSmoothing * Time.deltaTime);
        smoothedVelocity = Vector3.Lerp(smoothedVelocity, rawVelocity, blendFactor);
        lastPlayerPos = playerPos;
    }

    public Vector3 PredictPosition(Vector3 fromPos, Vector3 playerPos, float projectileSpeed)
    {
        float dist = Vector3.Distance(fromPos, playerPos);
        float travelTime = dist / Mathf.Max(projectileSpeed, 0.01f);

        return playerPos + smoothedVelocity * travelTime;        
    }
}