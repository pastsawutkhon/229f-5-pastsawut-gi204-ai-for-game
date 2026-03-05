using UnityEngine;

public class Move : MonoBehaviour
{
    [SerializeField]
    private float speed = 5f; // units per second, editable in inspector

    [SerializeField]
    private float turnSpeed = 120f; // degrees per second for rotation

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // forward/backward on W/S (Vertical axis) - inverted so W moves backward
        float v = -Input.GetAxis("Vertical");
        // turning left/right on A/D (Horizontal axis) but only for rotation
        float h = Input.GetAxis("Horizontal");

        // move along local Y axis (up/down)
        if (Mathf.Abs(v) > 0f)
        {
            transform.Translate(transform.up * v * speed * Time.deltaTime, Space.World);
        }

        // rotate about Z axis (roll)
        if (Mathf.Abs(h) > 0f)
        {
            transform.Rotate(Vector3.forward, h * turnSpeed * Time.deltaTime);
        }
    }
}
