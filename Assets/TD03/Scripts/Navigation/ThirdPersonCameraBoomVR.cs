using UnityEngine;

// TD3 §3.6 / Annexe B — caméra « sur perche » : le XR Origin suit l'avatar
// et se décale latéralement selon le yaw de la tête. À placer sur le XR Origin.
public class ThirdPersonCameraBoomVR : MonoBehaviour
{
    public Transform target;        // ThirdPersonAvatar
    public Transform head;          // Main Camera
    public float distance = 3f;     // distance derrière l'avatar
    public float height = 1.5f;     // hauteur
    public float lateralMax = 1f;   // décalage latéral maximal
    public float followSpeed = 5f;  // lissage

    public HeadInHandController headInHand;   // facultatif : la perche se met en pause pendant Head-in-Hand

    void LateUpdate()
    {
        if (headInHand != null && headInHand.IsActive) return;
        // Cap de la perche = orientation du rig (tournée par Snap/Continuous Turn), pas celle de l'avatar :
        // sinon, quand l'avatar se retourne (recul), la caméra traverse l'avatar de l'autre côté.
        Vector3 forward = transform.forward;
        forward.y = 0f;
        forward.Normalize();
        Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;

        Vector3 baseOffset = -forward * distance + Vector3.up * height;

        // Décalage latéral selon l'écart de yaw entre la tête et l'avatar (±45° => ±lateralMax)
        float deltaYaw = Mathf.DeltaAngle(transform.eulerAngles.y, head.eulerAngles.y);
        float sideFactor = Mathf.Clamp(deltaYaw / 45f, -1f, 1f);
        Vector3 sideOffset = right * sideFactor * lateralMax;

        Vector3 desiredPos = target.position + baseOffset + sideOffset;
        transform.position = Vector3.Lerp(transform.position, desiredPos, followSpeed * Time.deltaTime);
    }
}
