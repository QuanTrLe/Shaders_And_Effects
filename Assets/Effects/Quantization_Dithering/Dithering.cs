using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Dithering : MonoBehaviour
{
    public bool enableDither = true;
    public Shader dithering;
    private Material ditheringMat;

    // the spread for the noise and the threshold map size
    public float noiseSpread = 0.5f;
    [Range(0, 2)]
    public int bayerLevel = 1;

    // how many colors in each channel 
    [Range(2,8)]
    public int redColorRange = 2;
    [Range(2,8)]
    public int greenColorRange = 2;
    [Range(2,8)]
    public int blueColorRange = 2;

    // testing with color palette swaps
    public bool paletteSwap = false;
    public Color[] paletteColors;

    // downscale or not and how many times (steps * 2)
    public bool downscale = true;
    [Range(1, 8)]
    public int downscaleSteps;
    private RenderTexture[] downscaleTextures;

    // sharpening details
    public bool sharpen = false;
    [Range(0.1f, 5.0f)]
    public float sharpenAmount = 1.0f;


    // Start is called before the first frame update
    void OnEnable()
    {
        ditheringMat = new Material(dithering);
        ditheringMat.hideFlags = HideFlags.HideAndDontSave;
    }


    void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        // setting vars for the shader
        ditheringMat.SetFloat("_NoiseSpread", noiseSpread);
        ditheringMat.SetInt("_BayerLevel", bayerLevel);
        ditheringMat.SetFloat("_SharpenAmount", sharpenAmount);

        ditheringMat.SetInt("_RedColorRange", redColorRange);
        ditheringMat.SetInt("_GreenColorRange", greenColorRange);
        ditheringMat.SetInt("_BlueColorRange", blueColorRange);

        // stats for downscaling
        int width = source.width;
        int height = source.height;
        RenderTexture currentSource = source;

        // if we are sharpening before dithering
        RenderTexture sharpenPass = RenderTexture.GetTemporary(source.width, source.height, 0, source.format);
        if (sharpen)
        {
            Graphics.Blit(currentSource, sharpenPass, ditheringMat, 2);
            currentSource = sharpenPass;
        }

        // if we are downscaling
        if (downscale)
        {
            // make render textures and blit over for downscaling, aka gpu downscaling
            downscaleTextures = new RenderTexture[downscaleSteps];

            for (int i = 0; i < downscaleSteps; ++i)
            {
                // halve down the size each step
                width /= 2;
                height /= 2;

                // make the render texture and blit it over
                RenderTexture currentTexture = RenderTexture.GetTemporary(width, height, 0, source.format);
                currentTexture.filterMode = FilterMode.Point;
                downscaleTextures[i] = currentTexture;

                // Graphics.Blit(currentSource, currentDestination, ditheringMat, 2);
                Graphics.Blit(currentSource, currentTexture);
                currentSource = currentTexture;
            }

            // release all the temp we had
            for (int i = 0; i < downscaleSteps; ++i)
            {
                RenderTexture.ReleaseTemporary(downscaleTextures[i]);
            }
        }

        // dithering itself
        RenderTexture ditherPass = RenderTexture.GetTemporary(source.width, source.height, 0, source.format);
        if (enableDither)
        {
            if (!paletteSwap)
            {
                Graphics.Blit(currentSource, ditherPass, ditheringMat, 0); // normal dithering 
            }
            else
            {
                // have to do this bc no implicit cast between Color and float4
                Vector4[] paletteArray = new Vector4[8]
                {
                    new Vector4(-1, -1, -1, -1), new Vector4(-1, -1, -1, -1),
                    new Vector4(-1, -1, -1, -1), new Vector4(-1, -1, -1, -1),
                    new Vector4(-1, -1, -1, -1), new Vector4(-1, -1, -1, -1),
                    new Vector4(-1, -1, -1, -1), new Vector4(-1, -1, -1, -1)
                }; 
                // any remaining unset element will be signifier to stop for shader
                for (int i = 0; i < paletteColors.Length; ++i) 
                {
                    paletteArray[i] = paletteColors[i];
                }

                ditheringMat.SetVectorArray("_PaletteColors", paletteArray);
                Graphics.Blit(currentSource, ditherPass, ditheringMat, 1); // grey scale and dither with color palette 
            }
            currentSource = ditherPass;
        }

        // transfer everything to destination
        Graphics.Blit(currentSource, destination);
        RenderTexture.ReleaseTemporary(ditherPass);
        RenderTexture.ReleaseTemporary(sharpenPass);
    }


    void OnDisable()
    {
        ditheringMat = null;
    }
}
