using UnityEngine;

public class selfrotate : MonoBehaviour
{
    [Tooltip("Rotation speed in degrees per second around the local Z axis.")]
    [SerializeField] private float speed = 1f;

    private Quaternion previousRotation;
    private Quaternion currentRotation;
    private float stepAngle;

    private void OnEnable()
    {
        previousRotation = currentRotation = transform.localRotation;
        stepAngle = 0f;
    }

    private void FixedUpdate()
    {
        previousRotation = currentRotation;
        stepAngle = speed * Time.fixedDeltaTime;
        currentRotation = previousRotation * Quaternion.AngleAxis(stepAngle, Vector3.forward);
    }

    private void Update()
    {
        // Render between the previous and current fixed-step states.
        float alpha = Mathf.Clamp01((Time.time - Time.fixedTime) / Time.fixedDeltaTime);
        float renderAngle = Mathf.Lerp(0f, stepAngle, alpha);
        transform.localRotation = previousRotation * Quaternion.AngleAxis(renderAngle, Vector3.forward);
    }
}
