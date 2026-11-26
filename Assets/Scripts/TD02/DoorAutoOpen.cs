using System.Collections;
using UnityEngine;

// TD7 §6 — XR Push Button > select/activate -> OpenDoor() ; refermeture auto après closeDelay.
public class DoorAutoOpen : MonoBehaviour
{
    public Rigidbody doorBody;
    public HingeJoint doorJoint;
    public float closeDelay = 5f;
    public float openAngle = 80f;        // angle d'ouverture cible (dans les limites du Hinge)
    public float openMotorSpeed = 90f;   // °/s
    public float motorForce = 50f;       // couple max du moteur du Hinge
    public float closedTolerance = 3f;   // angle sous lequel la porte est considérée fermée
    public float phaseTimeout = 5f;      // sécurité : durée max d'une phase d'ouverture / fermeture

    RigidbodyConstraints unlockedConstraints;
    Coroutine routine;

    void Awake()
    {
        if (doorBody == null) doorBody = GetComponentInChildren<Rigidbody>(true);
        if (doorJoint == null) doorJoint = doorBody.GetComponent<HingeJoint>();
        unlockedConstraints = doorBody.constraints;
        SetMotor(0f, true);
        doorBody.constraints = RigidbodyConstraints.FreezeAll; // verrouillée au départ
    }

    public void OpenDoor() // à lier dans l'Inspector : Button > Select Entered / Activated
    {
        if (routine != null) return; // déjà en cours (ouverture, attente ou fermeture)
        routine = StartCoroutine(OpenThenClose());
    }

    // useMotor n'est active qu'une fois (Awake, porte fermee) : le repasser a false recree le joint PhysX,
    // dont l'angle devient NaN puis est recale sur la position courante. "Moteur coupe" = force nulle.
    void SetMotor(float velocity, bool free = false)
    {
        var m = doorJoint.motor;
        m.targetVelocity = velocity;
        m.force = free ? 0f : motorForce;
        m.freeSpin = false;
        doorJoint.motor = m;
        doorJoint.useMotor = true;
    }

    IEnumerator OpenThenClose()
    {
        // 1) déverrouiller
        doorBody.constraints = unlockedConstraints;

        // 2) ouvrir au moteur jusqu'à openAngle (ou timeout)
        SetMotor(openMotorSpeed);
        for (float t = 0f; doorJoint.angle < openAngle && t < phaseTimeout; t += Time.deltaTime)
            yield return null;
        SetMotor(0f); // le moteur à vitesse nulle maintient la porte ouverte

        // 3) attendre
        yield return new WaitForSeconds(closeDelay);

        // 4) refermer
        SetMotor(-openMotorSpeed);
        for (float t = 0f; doorJoint.angle > closedTolerance && t < phaseTimeout; t += Time.deltaTime)
            yield return null;

        // 5) reverrouiller
        SetMotor(0f, true);
        doorBody.constraints = RigidbodyConstraints.FreezeAll;
        routine = null;
    }
}
