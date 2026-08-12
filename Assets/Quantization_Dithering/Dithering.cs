using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Dithering : MonoBehaviour
{
    public Shader dithering;
    private Material ditheringMat;

    [Range(2, 8)]
    public int downscaleRatio = 2;

    private int downscaleSteps;
    private RenderTexture[] downscaleTextures;

    // Start is called before the first frame update
    void OnEnable()
    {
        ditheringMat = new Material(dithering);
        ditheringMat.hideFlags = HideFlags.HideAndDontSave;

        // get how many textures we have to have for the gpu downscaling
        downscaleSteps = downscaleRatio / 2;
        Debug.Log("Downscale step amount: " + downscaleSteps);
        downscaleTextures = new RenderTexture[downscaleSteps];

        // initializing the renderTextures, each half smaller than the size before
        int resolutionWidth = Screen.currentResolution.width;
        int resolutionHeight = Screen.currentResolution.height;

        for (int i = 0; i < downscaleSteps; ++i)
        {
            resolutionWidth = (int)Mathf.Ceil(resolutionWidth / 2);
            resolutionHeight = (int)Mathf.Ceil(resolutionHeight / 2);

            downscaleTextures[i] = new RenderTexture(resolutionWidth, resolutionHeight, 16);
            downscaleTextures[i].filterMode = FilterMode.Point;
            downscaleTextures[i].Create();
        }
    }

    // so that we can change vars of the filters while playing and see results real time
    void Update()
    {
        
    }

    void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        // downscaling
        Graphics.Blit(source, downscaleTextures[0]);
        for (int i = 1; i < downscaleSteps; ++i)
        {
            Graphics.Blit(downscaleTextures[i - 1], downscaleTextures[i]);
        }

        // upscaling
        if (downscaleSteps > 1)
        {
            for (int i = downscaleSteps - 1; i > 0; --i)
            {
                Graphics.Blit(downscaleTextures[i], downscaleTextures[i - 1]);
            }
        }
        Graphics.Blit(downscaleTextures[0], destination);

        // releasing temporaries
        // for (int i = 0; i < downscaleSteps; ++i)
        // {
        //     RenderTexture.ReleaseTemporary(downscaleTextures[i]);
        // }
    }

    void OnDisable()
    {
        ditheringMat = null;
    }
}
