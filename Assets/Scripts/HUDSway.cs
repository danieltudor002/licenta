using UnityEngine;

public class HUDSway : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputManager inputManager;
    [SerializeField] private RectTransform hudPanel;

    [Header("Sway")]
    [SerializeField] private float shiftMultiplier = 1f;
    [SerializeField] private float maxShift = 20f;
    [SerializeField] private float smoothing = 8f;

    private RectTransform rectTransform;
    private Vector2 currentOffset;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    void LateUpdate()
    {
        bool isPlaying = GameManager.Instance != null && GameManager.Instance.CurrentState == GameManager.GameState.Playing;
        Vector2 target = isPlaying ? -inputManager.LookInput * shiftMultiplier : Vector2.zero;
        currentOffset = Vector2.Lerp(currentOffset, target, smoothing * Time.deltaTime);
        rectTransform.anchoredPosition = SoftClamp(currentOffset);
    }

    private Vector2 SoftClamp(Vector2 v)
    {
        float mag = v.magnitude;

        if (mag < 0.001f) 
        {
            return Vector2.zero;
        }

        return v.normalized * (maxShift * mag / (mag + maxShift));
    }
}