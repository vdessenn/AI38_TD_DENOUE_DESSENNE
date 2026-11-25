using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// TD7 §7 — clé insérée dans le Keyhole (XRSocketInteractor) puis tournée > unlockAngle.
public class DoorLockByKey : MonoBehaviour
{
    public XRSocketInteractor socket;   // sur Keyhole
    public Rigidbody doorBody;
    public float unlockAngle = 45f;

    bool keyInserted;
    bool unlocked;
    Transform key;
    RigidbodyConstraints unlockedConstraints;

    void Awake()
    {
        if (doorBody == null) doorBody = GetComponent<Rigidbody>();
        unlockedConstraints = doorBody.constraints;
        doorBody.constraints = RigidbodyConstraints.FreezeAll;
    }

    void OnEnable()
    {
        socket.selectEntered.AddListener(a => { keyInserted = true; key = a.interactableObject.transform; });
        socket.selectExited.AddListener(a => { keyInserted = false; key = null; });
    }

    void Update()
    {
        if (!keyInserted || unlocked) return;
        // TODO : angle de rotation locale de la clé (ex. Quaternion.Angle(Quaternion.identity, key.localRotation)
        //        ou key.localEulerAngles autour de l'axe de la serrure) >= unlockAngle -> débloquer la porte.
        // NB : la clé doit pouvoir tourner dans le socket (grab Direct, Track Rotation actif).
    }
}
