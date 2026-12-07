using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private PrometeoCarController carTransform;
    [SerializeField] private Transform target;
    [SerializeField, Min(0.1f)] private float followSpeed = 8f;
    [SerializeField, Min(0.1f)] private float lookSpeed = 12f;

    private static readonly Vector3 Offset = new Vector3(0f, 3.5f, -6.5f);

    public void Init(PrometeoCarController car)
    {
        carTransform = car;
        transform.position = GetTargetPosition();
        transform.LookAt(car.transform.position + Vector3.up);
    }

    private void LateUpdate()
    {
        if (!carTransform)
            return;

        transform.position = Vector3.Lerp(transform.position, GetTargetPosition(),
            1f - Mathf.Exp(-followSpeed * Time.deltaTime));

        Vector3 lookDirection = carTransform.transform.position + Vector3.up - transform.position;
        if (lookDirection.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDirection),
                1f - Mathf.Exp(-lookSpeed * Time.deltaTime));
        }
    }

    private Vector3 GetTargetPosition()
    {
        return target ? target.position : carTransform.transform.TransformPoint(Offset);
    }
}
