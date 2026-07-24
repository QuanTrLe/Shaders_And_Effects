using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chromatic_Abberation : MonoBehaviour
{

    public Shader chromatic;
    private Material chromaticMat;

    // Start is called before the first frame update
    void OnEnable()
    {
        chromaticMat = new Material(chromatic);
        chromaticMat.hideFlags = HideFlags.HideAndDontSave;
    }

    // so that we can change vars of the filters while playing and see results real time
    // void Update()
    // {
        
    // }

    void OnDisable()
    {
        chromaticMat = null;
    }

    void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        Graphics.Blit(source, destination, chromaticMat);
    }
}
