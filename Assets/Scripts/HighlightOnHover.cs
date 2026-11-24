using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class HighlightOnHover : MonoBehaviour
{
    private Renderer rend;
    private Color baseColor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rend = GetComponent<Renderer>();
        baseColor = rend.material.color;
    }

    public void OnHoverEnter() => rend.material.color = Color.yellow;

    public void OnHoverExit() => rend.material.color = baseColor;

    // Update is called once per frame
    void Update()
    {
        
    }
}
