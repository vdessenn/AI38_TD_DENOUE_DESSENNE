using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// TD7 §5.6 — la porte ne s'ouvre que si la poignée est saisie ET abaissée au-delà d'un seuil.
public class DoorLockByHandle : MonoBehaviour
{
    [Header("Références")]
    public HingeJoint handleJoint;           // V1 : angle de la poignée physique
    public XRGrabInteractable handleGrab;    // V1 : poignée ; V2 : grab de la porte
    public Rigidbody doorBody;
    public HingeJoint doorJoint;
    public HandleRotatorV2 handleRotator;    // V2 uniquement : angle virtuel (laisser vide en V1)

    [Header("Paramètres")]
    public float unlockAngle = 45f;
    public float doorClosedAngleTolerance = 5f;

    bool isUnlocked;
    RigidbodyConstraints unlockedConstraints;
    RigidbodyConstraints lockedConstraints;

    void Awake()
    {
        if (doorBody == null) doorBody = GetComponent<Rigidbody>();
        unlockedConstraints = doorBody.constraints; // état "normal" défini dans l'Inspector
        lockedConstraints = RigidbodyConstraints.FreezeAll;
    }

    void Start() => LockDoor();

    // V1 : |handleJoint.angle| ; V2 : handleRotator.CurrentAngle
    float HandleAngle => handleRotator != null ? handleRotator.CurrentAngle : Mathf.Abs(handleJoint.angle);

    void Update()
    {
        // TODO (à écrire toi-même, cf. annexe du sujet) :
        //  - sortir si une référence essentielle est null
        //  - si !isUnlocked : handleGrab.isSelected && HandleAngle >= unlockAngle -> UnlockDoor()
        //  - sinon : si !handleGrab.isSelected && |doorJoint.angle| <= doorClosedAngleTolerance -> LockDoor()
    }

    public void UnlockDoor() { isUnlocked = true;  doorBody.constraints = unlockedConstraints; }
    public void LockDoor()   { isUnlocked = false; doorBody.constraints = lockedConstraints; }
}
