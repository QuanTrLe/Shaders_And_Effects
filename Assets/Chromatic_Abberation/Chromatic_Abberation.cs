using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chromatic_Abberation : MonoBehaviour
{

    public Shader chromatic;
    private Material chromaticMat;

    public Vector3 color_offset = new Vector3(0.0f, 0.0f, 0.0f);

    [Range(0.01f, 5.0f)]
    public float intensity = 1.0f; // how strong the effect
    [Range(0.01f, 5.0f)]
    public float hardness = 1.0f;

    public Vector2 focal_offset = new Vector2(0.0f, 0.0f); // center where everything's clear
    public Vector2 radius = new Vector2(1.0f, 1.0f);

    // Start is called before the first frame update
    void OnEnable()
    {
        chromaticMat = new Material(chromatic);
        chromaticMat.hideFlags = HideFlags.HideAndDontSave;

        chromaticMat.SetVector("_ColorOffset", color_offset);
        chromaticMat.SetVector("_FocalOffset", focal_offset);
        chromaticMat.SetVector("_Radius", radius);
        
        chromaticMat.SetFloat("_Intensity", intensity);
        chromaticMat.SetFloat("_Hardness", hardness);
    }

    // so that we can change vars of the filters while playing and see results real time
    void Update()
    {
        chromaticMat.SetVector("_ColorOffset", color_offset);
        chromaticMat.SetVector("_FocalOffset", focal_offset);
        chromaticMat.SetVector("_Radius", radius);

        chromaticMat.SetFloat("_Intensity", intensity);
        chromaticMat.SetFloat("_Hardness", hardness);
    }

    void OnDisable()
    {
        chromaticMat = null;
    }

    void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        Graphics.Blit(source, destination, chromaticMat);
    }
}
