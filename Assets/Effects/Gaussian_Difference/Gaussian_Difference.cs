using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gaussian_Difference : MonoBehaviour
{
    public Shader gd;
    private Material gdMat;

    // Start is called before the first frame update
    void OnEnable()
    {
        gdMat = new Material(gd);
        gdMat.hideFlags = HideFlags.HideAndDontSave;
    }

    // so that we can change vars of the filters while playing and see results real time
    void Update()
    {
    }

    void OnDisable()
    {
        gdMat = null;   
    }

    void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        Graphics.Blit(source, destination, gdMat);
    }
}
