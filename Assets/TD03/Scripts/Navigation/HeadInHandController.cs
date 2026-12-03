using UnityEngine;
using UnityEngine.InputSystem;

// Head-in-Hand : Tant que le bouton est maintenu, le mouvement
// de la main déplace le XR Origin (la tête reste libre).
public class HeadInHandController : MonoBehaviour
{
    public Transform head;                       // Main Camera
    public Transform hand;                       // RightHand Controller
    public InputActionProperty activateAction;   // bouton booléen (grip droit)
    public float gain = 1f;                      // amplification du mouvement

    bool isActive;
    public bool IsActive => isActive;   // lu par ThirdPersonCameraBoomVR pour ne pas écraser le déplacement
    Vector3 originStartPos;
    Vector3 handStartPos;

    void Update()
    {
        bool pressed = activateAction.action.IsPressed();

        if (pressed && !isActive)
        {
            isActive = true;
            originStartPos = transform.position;
            handStartPos = transform.InverseTransformPoint(hand.position);
        }
        else if (!pressed && isActive)
        {
            isActive = false;
        }

        if (isActive)
        {
            Vector3 deltaLocal = transform.InverseTransformPoint(hand.position) - handStartPos;
            Vector3 delta = transform.TransformVector(deltaLocal); // Transforme le delta en coordonnées mondiales
            // Annule le déplacement vertical
            delta.y = 0;
            transform.position = originStartPos + delta * gain;
        }
    }
}
