using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Vignette : MonoBehaviour
{
    public Shader vignette;
    private Material vignetteMat;

    [Range(1.0f, 5.0f)]
    public float vignetteIntensity = 1.0f;
    
    [Range(0.0f, 10.0f)]
    public float vignetteRoundness = 1.0f;

    [Range(0.0f, 10.0f)]
    public float vignetteSmoothness = 1.0f;

    public Color vignetteColor = Color.black;
    public Vector2 vignetteOffset = new Vector2(0.0f, 0.0f);
    public Vector2 vignetteSize = new Vector2(1.0f, 1.0f);

    // Start is called before the first frame update
    void OnEnable()
    {
        vignetteMat = new Material(vignette);
        vignetteMat.hideFlags = HideFlags.HideAndDontSave;

        vignetteMat.SetFloat("_VignetteIntensity", vignetteIntensity);
        vignetteMat.SetFloat("_VignetteRoundness", vignetteRoundness);
        vignetteMat.SetFloat("_VignetteSmoothness", vignetteSmoothness);
        vignetteMat.SetVector("_VignetteColor", vignetteColor);
        vignetteMat.SetVector("_VignetteSize", vignetteSize);
        vignetteMat.SetVector("_VignetteOffset", vignetteOffset);
    }

    // so that we can change vars of the filters while playing and see results real time
    void Update()
    {
        vignetteMat.SetFloat("_VignetteIntensity", vignetteIntensity);
        vignetteMat.SetFloat("_VignetteRoundness", vignetteRoundness);
        vignetteMat.SetFloat("_VignetteSmoothness", vignetteSmoothness);
        vignetteMat.SetVector("_VignetteColor", vignetteColor);
        vignetteMat.SetVector("_VignetteSize", vignetteSize);
        vignetteMat.SetVector("_VignetteOffset", vignetteOffset);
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
