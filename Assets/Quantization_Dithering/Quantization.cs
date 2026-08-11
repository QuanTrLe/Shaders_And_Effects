using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Quantization : MonoBehaviour
{
    [Range(2, 8)]
    public int downscaleRatio = 2;

    // Start is called before the first frame update
    void OnEnable()
    {
        int downscaleWidth = (int)Mathf.Ceil(Screen.currentResolution.width * 1/downscaleRatio);
        int downscaleHeight = (int)Mathf.Ceil(Screen.currentResolution.height * 1/downscaleRatio);

        Debug.Log(downscaleWidth);
        Debug.Log(downscaleHeight);
    }

    // so that we can change vars of the filters while playing and see results real time
    void Update()
    {
        
    }

    void OnDisable()
    {
        
    }

    void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        
    }
}
