using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals;

/// TD1 §5 — Raycast déformable et perception du poids (version simple, un seul script).
/// À mettre sur chaque objet RayOnly (qui a déjà un XR Grab Interactable).
/// Quand le rayon attrape l'objet :
///  - l'objet rejoint la position idéale avec un retard qui dépend du poids,
///  - il s'affaisse vers le bas proportionnellement au poids,
///  - le rayon droit est remplacé par une courbe de Bézier (P0 = manette, P1 = point de contrôle, P2 = objet).
[RequireComponent(typeof(XRGrabInteractable), typeof(LineRenderer))]
public class ObjetLourd : MonoBehaviour
{
    [Range(0.5f, 5f)] public float poids = 1f;
    [Tooltip("Vitesse de rattrapage pour un poids de 1 (divisée par le poids)")]
    public float vitesseRattrapage = 10f;
    [Tooltip("Affaissement vertical (m) pour le poids maximal (5)")]
    public float affaissementMax = 0.3f;
    [Tooltip("Hauteur (m) dont P1 est tiré vers le haut, par unité de poids")]
    public float courbure = 0.1f;

    XRGrabInteractable grab;
    LineRenderer courbe;
    XRRayInteractor rayon;
    Transform attache;
    Vector3 decalage;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        courbe = GetComponent<LineRenderer>();
        courbe.positionCount = 20;
        courbe.widthMultiplier = 0.005f;
        courbe.enabled = false;

        grab.selectEntered.AddListener(Attrape);
        grab.selectExited.AddListener(Relache);
    }

    void Attrape(SelectEnterEventArgs args)
    {
        rayon = args.interactorObject as XRRayInteractor;
        if (rayon == null) return; // grab direct : comportement normal

        // Position idéale = là où Unity mettrait l'objet ; on la retrouve via le point d'attache du rayon
        attache = args.interactorObject.GetAttachTransform(grab);
        decalage = attache.InverseTransformPoint(transform.position);

        grab.trackPosition = false; // c'est nous qui déplaçons l'objet (la rotation reste gérée par Unity)

        // On cache le rayon droit et on réutilise son matériau pour notre courbe
        rayon.GetComponent<XRInteractorLineVisual>().enabled = false;
        LineRenderer ligneDuRayon = rayon.GetComponent<LineRenderer>();
        ligneDuRayon.enabled = false;
        courbe.sharedMaterial = ligneDuRayon.sharedMaterial;
        courbe.enabled = true;
    }

    void Relache(SelectExitEventArgs args)
    {
        if (rayon == null) return;
        grab.trackPosition = true;
        rayon.GetComponent<LineRenderer>().enabled = true;
        rayon.GetComponent<XRInteractorLineVisual>().enabled = true;
        courbe.enabled = false;
        rayon = null;
    }

    void LateUpdate()
    {
        if (rayon == null) return;

        float poids01 = Mathf.InverseLerp(0.5f, 5f, poids); // 0 = léger, 1 = lourd

        // 1) Position idéale + affaissement vertical
        Vector3 ideale = attache.TransformPoint(decalage);
        Vector3 cible = ideale + Vector3.down * affaissementMax * poids01;

        // 2) Retard : on avance vers la cible, d'autant plus lentement que l'objet est lourd
        float t = 1f - Mathf.Exp(-(vitesseRattrapage / poids) * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, cible, t);

        // 3) Rayon courbé : Bézier quadratique
        Vector3 p0 = rayon.rayOriginTransform.position;
        Vector3 p2 = transform.position;
        float retard = Vector3.Distance(p2, ideale);
        Vector3 p1 = (p0 + p2) / 2f + Vector3.up * (courbure * poids + retard);

        for (int i = 0; i < courbe.positionCount; i++)
        {
            float u = i / (float)(courbe.positionCount - 1);
            Vector3 point = (1 - u) * (1 - u) * p0 + 2 * (1 - u) * u * p1 + u * u * p2;
            courbe.SetPosition(i, point);
        }

        // (optionnel) couleur du rayon : blanc si léger, rouge si lourd
        courbe.startColor = courbe.endColor = Color.Lerp(Color.white, Color.red, poids01);
    }
}
