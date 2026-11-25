using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(XRGrabInteractable))]
public class HandleRotator : MonoBehaviour
{
    [Header("Paramètres d'angle")]
    [Tooltip("Angle minimum de la poignée (en degrés).")]
    public float minAngle = 0f;

    [Tooltip("Angle maximum de la poignée (en degrés).")]
    public float maxAngle = 90f;

    [Tooltip("Déplacement vertical de la main (en mètres) correspondant à la rotation max.")]
    public float verticalRangeForMax = 0.5f;

    [Header("Axe de rotation")]
    [Tooltip("Axe de rotation LOCAL de la poignée (ex: (1,0,0) pour X, (0,1,0) pour Y, (0,0,1) pour Z).")]
    public Vector3 localRotationAxis = Vector3.right;

    [Header("Retour vers la position de repos")]
    [Tooltip("La poignée revient-elle progressivement à minAngle quand on la lâche ?")]
    public bool returnToRest = true;

    [Tooltip("Vitesse de retour vers minAngle (en degrés par seconde).")]
    public float returnSpeed = 90f;

    // Références
    private XRGrabInteractable grab;
    private Rigidbody rb;

    // État du grab
    private bool isGrabbed = false;
    private Transform grabbingHandTransform;

    // Pour calculer l'angle
    private float startHandY;
    private float startAngle;

    // Angle courant
    private float currentAngle;

    // Rotation locale de départ (avant qu'on commence à tourner la poignée)
    private Quaternion initialLocalRotation;

    public float CurrentAngle => currentAngle;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();

        rb.useGravity = false;
        rb.isKinematic = true;

        // On mémorise la rotation locale de base
        initialLocalRotation = transform.localRotation;

        currentAngle = minAngle;
        ApplyAngleToHandle();
    }

    void OnEnable()
    {
        grab.selectEntered.AddListener(OnGrabStarted);
        grab.selectExited.AddListener(OnGrabEnded);
    }

    void OnDisable()
    {
        grab.selectEntered.RemoveListener(OnGrabStarted);
        grab.selectExited.RemoveListener(OnGrabEnded);
    }

    void Update()
    {
        if (isGrabbed && grabbingHandTransform != null)
        {
            UpdateAngleFromHand();
        }
        else if (returnToRest)
        {
            ReturnToRestAngle();
        }

        ApplyAngleToHandle();
    }

    private void OnGrabStarted(SelectEnterEventArgs args)
    {
        isGrabbed = true;
        grabbingHandTransform = args.interactorObject.transform;

        startHandY = grabbingHandTransform.position.y;
        startAngle = currentAngle;
    }

    private void OnGrabEnded(SelectExitEventArgs args)
    {
        isGrabbed = false;
        grabbingHandTransform = null;
    }

    private void UpdateAngleFromHand()
    {
        float currentHandY = grabbingHandTransform.position.y;
        float deltaY = startHandY - currentHandY; // main vers le bas => deltaY positif

        float angleDelta = 0f;

        if (Mathf.Abs(verticalRangeForMax) > 0.0001f)
        {
            float t = deltaY / verticalRangeForMax;
            angleDelta = t * (maxAngle - minAngle);
        }

        float targetAngle = startAngle + angleDelta;
        currentAngle = Mathf.Clamp(targetAngle, minAngle, maxAngle);
    }

    private void ReturnToRestAngle()
    {
        if (Mathf.Approximately(currentAngle, minAngle))
            return;

        float direction = Mathf.Sign(minAngle - currentAngle);
        float delta = returnSpeed * Time.deltaTime * direction;
        float nextAngle = currentAngle + delta;

        bool depasseMin =
            (direction > 0f && nextAngle > minAngle) ||
            (direction < 0f && nextAngle < minAngle);

        if (depasseMin)
            nextAngle = minAngle;

        currentAngle = nextAngle;
    }

    private void ApplyAngleToHandle()
    {
        Vector3 axis = localRotationAxis.sqrMagnitude < 0.0001f
            ? Vector3.right
            : localRotationAxis.normalized;

        // Rotation = rotation d’origine * rotation autour de l’axe local
        Quaternion rotationOffset = Quaternion.AngleAxis(currentAngle, axis);
        transform.localRotation = initialLocalRotation * rotationOffset;
    }
}
