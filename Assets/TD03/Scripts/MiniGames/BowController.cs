using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// TD3 §6.2 / Annexe C — tir à l'arc bi-manuel. À placer sur l'arc.
// États : flèche libre -> encochée (nocked) -> tirée.
// Une flèche tenue par la main libre et approchée du point d'encoche s'y fixe ; la tension dépend
// de la distance main–corde ; le tir part quand la main se rapproche de nouveau de la corde.
public class BowController : MonoBehaviour
{
    public Transform stringRestPoint;       // position de repos de la corde
    public Transform arrowSocketPoint;      // point d'encoche (son +Z = direction de tir)
    public Animator bowAnimator;            // paramètre float "Tension" (facultatif)
    public XRGrabInteractable[] arrows;     // flèches utilisables
    public float nockDistance = 0.2f;       // distance d'encoche
    public float maxPullDistance = 0.45f;
    public float maxArrowSpeed = 25f;
    public float releaseRatio = 0.6f;       // tir quand la tension retombe sous ce ratio du pic
    public float minTensionToShoot = 0.25f;
    public Vector3 arrowTipLocalAxis = Vector3.up; // axe local de la pointe dans le prefab de flèche

    XRGrabInteractable current;     // flèche encochée
    Transform pullingHand;          // transform de la main qui tient la flèche
    bool arrowNocked;
    float peakTension;

    void Start()
    {
        // Les flèches n'entrent jamais en collision avec l'arc (sinon une flèche encochée pousse l'arc)
        var bowCols = GetComponentsInChildren<Collider>();
        foreach (var a in arrows)
            foreach (var ac in a.GetComponentsInChildren<Collider>())
                foreach (var bc in bowCols)
                    Physics.IgnoreCollision(ac, bc);
    }

    void Update()
    {
        if (!arrowNocked) { TryNock(); return; }

        float tension = Mathf.Clamp01(Vector3.Distance(pullingHand.position, stringRestPoint.position) / maxPullDistance);
        peakTension = Mathf.Max(peakTension, tension);
        if (bowAnimator != null && bowAnimator.runtimeAnimatorController != null) bowAnimator.SetFloat("Tension", tension);

        // La flèche suit la main le long de l'axe de tir (jamais devant le point d'encoche)
        float pull = Mathf.Clamp(Vector3.Dot(pullingHand.position - arrowSocketPoint.position, -arrowSocketPoint.forward), 0f, maxPullDistance);
        PlaceArrow(pull);

        // Tir : la main revient vers la corde après avoir tendu l'arc
        if (peakTension >= minTensionToShoot && tension < peakTension * releaseRatio)
            Release(peakTension);
    }

    void PlaceArrow(float pull)
    {
        var t = current.transform;
        t.position = arrowSocketPoint.position - arrowSocketPoint.forward * pull;
        t.rotation = arrowSocketPoint.rotation * Quaternion.FromToRotation(arrowTipLocalAxis, Vector3.forward);
    }

    void TryNock()
    {
        foreach (var a in arrows)
        {
            if (a == null || !a.isSelected) continue;
            if (Vector3.Distance(a.transform.position, arrowSocketPoint.position) > nockDistance) continue;

            var hand = a.firstInteractorSelecting.transform; // main qui tenait la flèche
            a.interactionManager.CancelInteractableSelection((UnityEngine.XR.Interaction.Toolkit.Interactables.IXRSelectInteractable)a);
            Nock(a, hand);
            return;
        }
    }

    // Encoche la flèche : elle suit ensuite la main 'hand' (appelable aussi directement pour tester)
    public void Nock(XRGrabInteractable a, Transform hand)
    {
        pullingHand = hand;
        a.enabled = false;                                   // plus de grab pendant la tension
        a.GetComponent<Rigidbody>().isKinematic = true;
        current = a;
        peakTension = 0f;
        arrowNocked = true;
    }

    void Release(float tension)
    {
        arrowNocked = false;
        var rb = current.GetComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.linearVelocity = arrowSocketPoint.forward * (tension * maxArrowSpeed);
        var proj = current.GetComponent<ArrowProjectile>();
        if (proj != null) proj.Launch();
        current.enabled = true;
        current = null;
        if (bowAnimator != null && bowAnimator.runtimeAnimatorController != null) bowAnimator.SetFloat("Tension", 0f);
    }
}
