using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ASCII : MonoBehaviour
{
    public Shader ascii;
    private Material asciiMat;

    // Start is called before the first frame update
    void OnEnable()
    {
        asciiMat = new Material(ascii);
        asciiMat.hideFlags = HideFlags.HideAndDontSave;
    }

    // so that we can change vars of the filters while playing and see results real time
    void Update()
    {
    }

    void OnDisable()
    {
        asciiMat = null;   
    }

    void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        Graphics.Blit(source, destination, asciiMat);
    }
}
