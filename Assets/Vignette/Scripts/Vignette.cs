using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Vignette : MonoBehaviour
{
    public Shader vignette;
    private Material vignetteMat;

    public Color vignetteColor = Color.black;

    // Start is called before the first frame update
    void OnEnable()
    {
        vignetteMat = new Material(vignette);
        vignetteMat.hideFlags = HideFlags.HideAndDontSave;

        vignetteMat.SetVector("_VignetteColor", vignetteColor);
    }

    void OnDisable()
    {
        vignetteMat = null;   
    }

    void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        Graphics.Blit(source, destination, vignetteMat);
    }
}
