using System.Collections;
using UnityEngine;

// TD7 §6 — XR Push Button > Activated() -> OpenDoor() ; refermeture auto après closeDelay.
public class DoorAutoOpen : MonoBehaviour
{
    public Rigidbody doorBody;
    public HingeJoint doorJoint;
    public float closeDelay = 5f;
    public float openMotorSpeed = 90f; // °/s, à ajuster (HingeJoint.useMotor)

    RigidbodyConstraints unlockedConstraints;
    Coroutine routine;

    void Awake()
    {
        if (doorBody == null) doorBody = GetComponent<Rigidbody>();
        unlockedConstraints = doorBody.constraints;
        doorBody.constraints = RigidbodyConstraints.FreezeAll; // verrouillée au départ
    }

    public void OpenDoor() // à lier dans l'Inspector : Button > Activated()
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(OpenThenClose());
    }

    IEnumerator OpenThenClose()
    {
        // TODO : 1) déverrouiller (contraintes) 2) ouvrir (doorJoint.motor/useMotor, ou rotation du transform)
        //        3) yield return new WaitForSeconds(closeDelay) 4) refermer 5) reverrouiller
        yield break;
    }
}
