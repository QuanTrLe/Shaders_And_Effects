using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Quantization : MonoBehaviour
{

    // Start is called before the first frame update
    void OnEnable()
    {
        Debug.Log(Screen.currentResolution.width);
        Debug.Log(Screen.currentResolution.height);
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
