using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals;

[RequireComponent(typeof(XRGrabInteractable), typeof(LineRenderer))]
public class PoidsVirtuel : MonoBehaviour
{
    public float poidsVirtuel = 1f;        // entre 0.5 (léger) et 15 (lourd)
    public float vitesseRattrapage = 10f;
    public float affaissementMax = 0.3f;   // en mètres, pour le poids maximal
    public float courbure = 0.1f;          // en mètres, par unité de poids

    XRGrabInteractable grab;
    LineRenderer rayonCourbe;
    XRRayInteractor rayon;
    Transform pointAttache;
    Vector3 decalage;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        rayonCourbe = GetComponent<LineRenderer>();
        rayonCourbe.positionCount = 20;
        rayonCourbe.widthMultiplier = 0.005f;
        rayonCourbe.enabled = false;

        grab.selectEntered.AddListener(Attrape);
        grab.selectExited.AddListener(Relache);
    }

    void Attrape(SelectEnterEventArgs args)
    {
        rayon = args.interactorObject as XRRayInteractor;
        if (rayon == null) return; // grab direct

        // Position idéale (donnée par le point d'attache du rayon)
        pointAttache = args.interactorObject.GetAttachTransform(grab);
        decalage = pointAttache.InverseTransformPoint(transform.position);

        grab.trackPosition = false; // c'est nous qui déplaçons l'objet

        // On remplace le rayon droit par notre rayon courbé
        rayon.GetComponent<XRInteractorLineVisual>().enabled = false;
        rayon.GetComponent<LineRenderer>().enabled = false;
        rayonCourbe.sharedMaterial = rayon.GetComponent<LineRenderer>().sharedMaterial;
        rayonCourbe.enabled = true;
    }

    void Relache(SelectExitEventArgs args)
    {
        if (rayon == null) return;
        grab.trackPosition = true;
        rayon.GetComponent<LineRenderer>().enabled = true;
        rayon.GetComponent<XRInteractorLineVisual>().enabled = true;
        rayonCourbe.enabled = false;
        rayon = null;
    }

    void LateUpdate()
    {
        if (rayon == null) return;

        // Position idéale + affaissement proportionnel au poids
        Vector3 ideale = pointAttache.TransformPoint(decalage);
        float poids01 = Mathf.InverseLerp(0.5f, 5f, poidsVirtuel);
        Vector3 cible = ideale + Vector3.down * affaissementMax * poids01;

        // Méthode A : interpolation, plus lente si l'objet est lourd
        float facteur = Mathf.Clamp01(vitesseRattrapage / poidsVirtuel * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, cible, facteur);

        // Rayon courbé : Bézier P0 (manette) - P1 (milieu tiré vers le haut) - P2 (objet)
        Vector3 p0 = rayon.rayOriginTransform.position;
        Vector3 p2 = transform.position;
        float retard = Vector3.Distance(p2, ideale);
        Vector3 p1 = (p0 + p2) / 2f + Vector3.up * (courbure * poidsVirtuel + retard);

        for (int i = 0; i < 20; i++)
        {
            float t = i / 19f;
            rayonCourbe.SetPosition(i, (1 - t) * (1 - t) * p0 + 2 * (1 - t) * t * p1 + t * t * p2);
        }
    }
}
