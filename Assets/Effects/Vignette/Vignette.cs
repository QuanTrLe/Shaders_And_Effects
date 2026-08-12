using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Vignette : MonoBehaviour
{
    public Shader vignette;
    private Material vignetteMat;

    [Range(1.0f, 5.0f)]
    public float intensity = 1.0f;
    
    [Range(0.0f, 10.0f)]
    public float roundness = 1.0f;

    [Range(0.0f, 10.0f)]
    public float smoothness = 1.0f;

    public Color color = Color.black;
    public Vector2 offset = new Vector2(0.0f, 0.0f);
    public Vector2 size = new Vector2(1.0f, 1.0f);

    // Start is called before the first frame update
    void OnEnable()
    {
        vignetteMat = new Material(vignette);
        vignetteMat.hideFlags = HideFlags.HideAndDontSave;

        vignetteMat.SetFloat("_Intensity", intensity);
        vignetteMat.SetFloat("_Roundness", roundness);
        vignetteMat.SetFloat("_Smoothness", smoothness);
        vignetteMat.SetVector("_Color", color);
        vignetteMat.SetVector("_Size", size);
        vignetteMat.SetVector("_Offset", offset);
    }

    // so that we can change vars of the filters while playing and see results real time
    void Update()
    {
        vignetteMat.SetFloat("_Intensity", intensity);
        vignetteMat.SetFloat("_Roundness", roundness);
        vignetteMat.SetFloat("_Smoothness", smoothness);
        vignetteMat.SetVector("_Color", color);
        vignetteMat.SetVector("_Size", size);
        vignetteMat.SetVector("_Offset", offset);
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
