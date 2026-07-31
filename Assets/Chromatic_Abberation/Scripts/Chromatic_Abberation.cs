using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chromatic_Abberation : MonoBehaviour
{

    public Shader chromatic;
    private Material chromaticMat;

    public Vector2 red_offset = new Vector2(0.0f, 0.0f);
    public Vector2 green_offset = new Vector2(0.0f, 0.0f);
    public Vector2 blue_offset = new Vector2(0.0f, 0.0f);

    // Start is called before the first frame update
    void OnEnable()
    {
        chromaticMat = new Material(chromatic);
        chromaticMat.hideFlags = HideFlags.HideAndDontSave;

        chromaticMat.SetVector("_RedOffset", red_offset);
        chromaticMat.SetVector("_BlueOffset", blue_offset);
        chromaticMat.SetVector("_GreenOffset", green_offset);
    }

    // so that we can change vars of the filters while playing and see results real time
    void Update()
    {
        chromaticMat.SetVector("_RedOffset", red_offset);
        chromaticMat.SetVector("_BlueOffset", blue_offset);
        chromaticMat.SetVector("_GreenOffset", green_offset);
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
