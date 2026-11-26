using UnityEngine;

// TD7 §8 (interaction libre) — plaque de pression façon Minecraft.
// La porte reste ouverte tant que la plaque est enfoncée : par le joueur (tête au-dessus de la plaque)
// ou par un objet physique posé dessus (ex. la clé). Elle se referme et se reverrouille quand la plaque est libre.
public class PressurePlateDoor : MonoBehaviour
{
    [Header("Plaque")]
    public Transform plate;                       // centre de la plaque (axes locaux X/Z = surface)
    public Transform visual;                      // mesh qui s'enfonce
    public Vector2 plateSize = new Vector2(0.9f, 0.9f);
    public float pressDepth = 0.02f;
    public float releaseDelay = 1f;               // comme Minecraft : la plaque reste active un instant

    [Header("Porte")]
    public Rigidbody doorBody;
    public HingeJoint doorJoint;
    public float openAngle = 80f;
    public float motorSpeed = 90f;
    public float motorForce = 50f;
    public float closedTolerance = 3f;

    public bool Pressed { get; private set; }

    RigidbodyConstraints unlockedConstraints;
    Vector3 visualRest;
    float releaseTimer;
    Transform head;

    void Awake()
    {
        if (doorBody == null) doorBody = GetComponentInChildren<Rigidbody>(true);
        if (doorJoint == null) doorJoint = doorBody.GetComponent<HingeJoint>();
        unlockedConstraints = doorBody.constraints;
        SetMotor(0f, true);
        doorBody.constraints = RigidbodyConstraints.FreezeAll;
        visualRest = visual.localPosition;
        if (Camera.main != null) head = Camera.main.transform;
    }

    bool IsSomethingOnPlate()
    {
        // joueur : la tête est au-dessus de la plaque
        if (head != null)
        {
            Vector3 p = plate.InverseTransformPoint(head.position);
            if (Mathf.Abs(p.x) <= plateSize.x / 2f && Mathf.Abs(p.z) <= plateSize.y / 2f && p.y > 0f && p.y < 2.5f) return true;
        }
        // objets : tout Rigidbody non kinematic posé sur la plaque
        var half = new Vector3(plateSize.x / 2f, 0.1f, plateSize.y / 2f);
        foreach (var c in Physics.OverlapBox(plate.position + plate.up * 0.1f, half, plate.rotation, ~0, QueryTriggerInteraction.Ignore))
            if (c.attachedRigidbody != null && !c.attachedRigidbody.isKinematic && c.attachedRigidbody != doorBody) return true;
        return false;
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

    void Update()
    {
        if (IsSomethingOnPlate()) { Pressed = true; releaseTimer = releaseDelay; }
        else if (Pressed && (releaseTimer -= Time.deltaTime) <= 0f) Pressed = false;

        visual.localPosition = Vector3.Lerp(visual.localPosition, visualRest + Vector3.down * (Pressed ? pressDepth : 0f), 20f * Time.deltaTime);

        if (Pressed)
        {
            doorBody.constraints = unlockedConstraints;
            SetMotor(doorJoint.angle < openAngle ? motorSpeed : 0f);   // 0 = maintient la porte ouverte
        }
        else if (doorBody.constraints != RigidbodyConstraints.FreezeAll)
        {
            if (doorJoint.angle > closedTolerance) SetMotor(-motorSpeed);
            else { SetMotor(0f, true); doorBody.constraints = RigidbodyConstraints.FreezeAll; }
        }
    }
}
