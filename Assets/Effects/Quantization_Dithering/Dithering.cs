using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Dithering : MonoBehaviour
{
    public Shader dithering;
    private Material ditheringMat;

    public bool downscale = true;
    [Range(2, 8)]
    public int downscaleRatio = 2;

    public float noiseSpread = 0.5f;

    private int downscaleSteps;
    private RenderTexture[] downscaleTextures;

    // Start is called before the first frame update
    void OnEnable()
    {
        ditheringMat = new Material(dithering);
        ditheringMat.hideFlags = HideFlags.HideAndDontSave;

        // how many textures we have to have for the gpu downscaling / how many times we do it
        downscaleSteps = downscaleRatio / 2;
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

        // setting vars for the shader
        Debug.Log("Screen Resolution: " + Screen.currentResolution.width + " x " + Screen.currentResolution.height);
        ditheringMat.SetInt("_ScreenWidth", Screen.currentResolution.width);
        ditheringMat.SetInt("_ScreenHeight", Screen.currentResolution.height);
        ditheringMat.SetFloat("_NoiseSpread", noiseSpread);
    }

    // so that we can change vars of the filters while playing and see results real time
    void Update()
    {
        ditheringMat.SetFloat("_NoiseSpread", noiseSpread);
    }

    void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        // dithering itself
        RenderTexture ditherPass = RenderTexture.GetTemporary(source.width, source.height, 0, source.format);
        Graphics.Blit(source, ditherPass, ditheringMat);

        // downscale or not after done dithering
        if (downscale)
        {
            // downscaling
            Graphics.Blit(ditherPass, downscaleTextures[0]);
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
            Graphics.Blit(downscaleTextures[0], ditherPass);   
        }

        // transfer everything to destination
        Graphics.Blit(ditherPass, destination);
        RenderTexture.ReleaseTemporary(ditherPass);
    }

    void OnDisable()
    {
        ditheringMat = null;
    }
}
