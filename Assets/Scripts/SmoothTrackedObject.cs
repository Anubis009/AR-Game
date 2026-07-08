using UnityEngine;

public class SmoothTrackedObject : MonoBehaviour
{
    [SerializeField]
    private float positionSmoothSpeed = 10f;

    [SerializeField]
    private float rotationSmoothSpeed = 10f;

    private Vector3 targetPosition;
    private Quaternion targetRotation;

    private bool initialized = false;

    public void SetTarget(Transform target)
    {
        targetPosition = target.position;
        targetRotation = target.rotation;

        if (!initialized)
        {
            transform.position = targetPosition;
            transform.rotation = targetRotation;

            initialized = true;
        }
    }

    private void Update()
    {
        if (!initialized)
            return;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            Time.deltaTime * positionSmoothSpeed);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            Time.deltaTime * rotationSmoothSpeed);
    }
}