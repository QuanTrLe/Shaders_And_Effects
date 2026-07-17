using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Vignette : MonoBehaviour
{
    public Shader vignetteShader;
    private Material vignetteMat;

    // Start is called before the first frame update
    void onEnable()
    {
        vignetteMat = new Material(vignetteShader);
        vignetteMat.hideFlags = HideFlags.HideAndDontSave;
    }

    void onDisable()
    {
        vignetteMat = null;   
    }

    void OnRenderImage()
    {
        
    }
}
