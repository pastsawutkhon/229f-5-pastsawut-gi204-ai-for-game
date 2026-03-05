using UnityEngine;

public class Camera : MonoBehaviour
{
    [Header("Follow Settings")]
    public string targetTag = "ghost";
    public Vector3 offset = new Vector3(0, 5, -10);
    [Range(0.001f, 1f)]
    public float smoothSpeed = 0.125f;

    private Transform target;

    void Start()
    {
        GameObject go = GameObject.FindWithTag(targetTag);
        if (go != null)
        {
            target = go.transform;
        }
        else
        {
            Debug.LogWarning($"Camera script could not find an object with tag '{targetTag}'.");
        }
    }

    // LateUpdate for camera movement so it follows after all other objects have moved
    void LateUpdate()
    {
        if (target == null)
            return;

        // compute world space offset based on target rotation
        Vector3 rotatedOffset = target.rotation * offset;
        Vector3 desiredPosition = target.position + rotatedOffset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;

        // always look at the ghost so camera direction stays correct
        transform.LookAt(target);
    }
}
