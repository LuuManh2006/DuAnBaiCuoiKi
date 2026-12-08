using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    public Transform cameraTransform;

    [Range(0f, 1f)]
    public float parallaxX = 0.3f;

    [Range(0f, 1f)]
    public float parallaxY = 0.2f;

    private Vector3 lastCameraPosition;

    void Start()
    {
        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform;
        }

        lastCameraPosition = cameraTransform.position;
    }

    void LateUpdate()
    {
        if (cameraTransform == null) return;

        Vector3 delta = cameraTransform.position - lastCameraPosition;

        transform.position += new Vector3( delta.x * parallaxX, delta.y * parallaxY, 0f);

        lastCameraPosition = cameraTransform.position;
    }
}