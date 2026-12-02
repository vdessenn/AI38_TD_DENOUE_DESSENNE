using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// TD7 §7 — clé insérée dans le Keyhole (XRSocketInteractor), puis tournée (rotation de la main
// autour de l'axe de la serrure) au-delà de unlockAngle -> la porte est déverrouillée.
public class DoorLockByKey : MonoBehaviour
{
    [Header("Références")]
    public XRSocketInteractor socket;      // sur Keyhole
    public XRGrabInteractable key;         // la clé (Select Mode = Multiple)
    public Transform snapPoint;            // KeySnapPoint : son axe Z est l'axe de rotation de la clé
    public Rigidbody doorBody;             // Rigidbody de la porte

    [Header("Paramètres")]
    public float unlockAngle = 45f;
    public float maxTurnAngle = 90f;
    public float settleTime = 0.3f;        // temps laissé au socket pour amener la clé sur le snap point

    public bool KeyInserted { get; private set; }
    public bool IsUnlocked { get; private set; }
    public float TurnAngle { get; private set; }

    RigidbodyConstraints unlockedConstraints;
    Transform hand;                        // interactor de la main qui tourne la clé
    Quaternion handStartRot;
    float turnAtGrab;
    bool settled;

    void Awake()
    {
        if (doorBody == null) doorBody = GetComponentInChildren<Rigidbody>(true);
        unlockedConstraints = doorBody.constraints;
        doorBody.constraints = RigidbodyConstraints.FreezeAll; // porte verrouillée au départ
    }

    void OnEnable()
    {
        socket.selectEntered.AddListener(OnKeyInserted);
        key.selectEntered.AddListener(OnKeyGrabbed);
        key.selectExited.AddListener(OnKeyReleased);
    }

    void OnDisable()
    {
        socket.selectEntered.RemoveListener(OnKeyInserted);
        key.selectEntered.RemoveListener(OnKeyGrabbed);
        key.selectExited.RemoveListener(OnKeyReleased);
    }

    void OnKeyInserted(SelectEnterEventArgs args)
    {
        KeyInserted = true;
        StartCoroutine(FreezeKeyInPlace());
    }

    // Une fois la clé sur le snap point, la main ne doit plus la déplacer : seule la rotation scriptée compte.
    IEnumerator FreezeKeyInPlace()
    {
        yield return new WaitForSeconds(settleTime);
        key.trackPosition = false;
        key.trackRotation = false;
        settled = true;
    }

    void OnKeyGrabbed(SelectEnterEventArgs args)
    {
        if (!KeyInserted || args.interactorObject == (IXRSelectInteractor)socket) return;
        hand = args.interactorObject.transform;
        handStartRot = hand.rotation;
        turnAtGrab = TurnAngle;
    }

    void OnKeyReleased(SelectExitEventArgs args)
    {
        if (args.interactorObject != (IXRSelectInteractor)socket) hand = null;
    }

    void Update()
    {
        if (!KeyInserted || !settled || hand == null) return;

        // roll de la main autour de l'axe de la serrure depuis la saisie
        Vector3 axis = snapPoint.forward;
        (hand.rotation * Quaternion.Inverse(handStartRot)).ToAngleAxis(out float angle, out Vector3 rotAxis);
        if (angle > 180f) angle -= 360f;
        float roll = angle * Vector3.Dot(rotAxis, axis);
        TurnKey(turnAtGrab + roll);
    }

    // Public : permet aussi de tester sans main (TurnKey(50)).
    public void TurnKey(float angle)
    {
        TurnAngle = Mathf.Clamp(angle, 0f, maxTurnAngle);
        key.transform.rotation = snapPoint.rotation * Quaternion.AngleAxis(TurnAngle, Vector3.forward);
        if (!IsUnlocked && TurnAngle >= unlockAngle) UnlockDoor();
    }

    void UnlockDoor()
    {
        IsUnlocked = true;
        doorBody.constraints = unlockedConstraints;
    }
}
