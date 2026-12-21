using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Camera playerCamera;

    void Awake()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }
    }

    void LateUpdate()
    {
        if (playerCamera == null) return;

        Vector3 dirToCamera = playerCamera.transform.position - transform.position;
        dirToCamera.y = 0f;

        if (dirToCamera.sqrMagnitude < 0.001f) return;

        transform.rotation = Quaternion.LookRotation(dirToCamera);
    }
}