using UnityEngine;

[ExecuteAlways]
public class S_CameraLookAt : MonoBehaviour
{
    [Header("Target")]
    public Transform target;
    public Vector3 targetOffset = Vector3.zero;

    [Header("Rotation")]
    public float rotationSpeed = 5f;
    public float smoothStop = 3f;

    [Header("Cadrage")]
    [Tooltip("Décale la caméra dans son propre repère (X = droite, Y = haut) sans changer l'angle. Animé par S_CameraFocus.")]
    public Vector3 screenOffset = Vector3.zero;

    private float currentAngle;
    private float rotationVelocity;
    private Vector3 appliedOffset; // décalage appliqué à la frame précédente

    void OnEnable()
    {
        appliedOffset = Vector3.zero;
        UpdateAngle();
    }

    void Update()
    {
        if (target == null)
            return;

        if (Application.isPlaying)
        {
            if (Input.GetMouseButton(0))
            {
                rotationVelocity = Input.GetAxis("Mouse X") * rotationSpeed;
            }
            else
            {
                rotationVelocity = Mathf.Lerp(rotationVelocity, 0f, smoothStop * Time.deltaTime);
            }

            currentAngle += rotationVelocity;
        }

        Vector3 center = target.position + targetOffset;

        // Position sans le décalage de la frame précédente, pour ne pas dériver
        Vector3 basePos = transform.position - appliedOffset;

        float height = basePos.y;
        float distance = Vector3.Distance(
            new Vector3(basePos.x, 0, basePos.z),
            new Vector3(center.x, 0, center.z)
        );

        float angle = currentAngle * Mathf.Deg2Rad;

        Vector3 newBase = new Vector3(
            center.x + Mathf.Sin(angle) * distance,
            height,
            center.z + Mathf.Cos(angle) * distance
        );

        Vector3 direction = center - newBase;
        Quaternion rot = direction.sqrMagnitude > 0.001f
            ? Quaternion.LookRotation(direction)
            : transform.rotation;

        appliedOffset = rot * screenOffset;

        transform.SetPositionAndRotation(newBase + appliedOffset, rot);
    }

    void UpdateAngle()
    {
        if (target == null)
            return;

        Vector3 direction = transform.position - target.position;
        currentAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
    }

    void OnDrawGizmos()
    {
        if (target == null)
            return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, target.position + targetOffset);

        Gizmos.color = Color.red;
        Gizmos.DrawSphere(target.position + targetOffset, 0.1f);
    }
}