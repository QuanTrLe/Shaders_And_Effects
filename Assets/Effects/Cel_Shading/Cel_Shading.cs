using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cel_Shading : MonoBehaviour
{
    public Shader cel;
    private Material celMat;

    // Start is called before the first frame update
    void OnEnable()
    {
        celMat = new Material(cel);
        celMat.hideFlags = HideFlags.HideAndDontSave;
    }

    // so that we can change vars of the filters while playing and see results real time
    void Update()
    {
    }

    void OnDisable()
    {
        celMat = null;   
    }

    void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        Graphics.Blit(source, destination, celMat);
    }
}
