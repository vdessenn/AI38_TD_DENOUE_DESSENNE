using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// TD3 §7.4 — bouton de reset : à la sélection (rayon/poke), appelle ChambouleGameManager.ResetGame().
[RequireComponent(typeof(XRSimpleInteractable))]
public class ResetButton : MonoBehaviour
{
    public ChambouleGameManager manager;

    void OnEnable()  { GetComponent<XRSimpleInteractable>().selectEntered.AddListener(OnSelect); }
    void OnDisable() { GetComponent<XRSimpleInteractable>().selectEntered.RemoveListener(OnSelect); }

    void OnSelect(UnityEngine.XR.Interaction.Toolkit.SelectEnterEventArgs _) { manager.ResetGame(); }
}
