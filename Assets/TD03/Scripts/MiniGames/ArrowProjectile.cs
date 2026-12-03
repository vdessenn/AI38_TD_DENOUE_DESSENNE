using UnityEngine;

// TD3 §8 (extension physique de la flèche) : pendant le vol, la flèche s'oriente selon sa vitesse ;
// à l'impact, elle se plante (kinematic).
[RequireComponent(typeof(Rigidbody))]
public class ArrowProjectile : MonoBehaviour
{
    public Vector3 tipLocalAxis = Vector3.up;   // axe local de la pointe
    bool flying;
    Rigidbody rb;

    void Awake() { rb = GetComponent<Rigidbody>(); }

    public void Launch() { flying = true; }

    void FixedUpdate()
    {
        if (flying && rb.linearVelocity.sqrMagnitude > 0.25f)
            rb.MoveRotation(Quaternion.LookRotation(rb.linearVelocity) * Quaternion.FromToRotation(tipLocalAxis, Vector3.forward) * Quaternion.identity);
    }

    void OnCollisionEnter(Collision c)
    {
        if (!flying) return;
        flying = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
    }
}
