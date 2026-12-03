# Color Quantization & Dithering

## Summary
This shader is a combination of mainly two different effects (downsampling and dithering) in order to take a 3D model / scene and make it look pixel art-esque. The shader also includes toggleable options for color swapping when dithering and a pass of sharpening pass afterwards. The sharpening pass is done in order to preserve details of models and especially visually busy scenes like a field of grass. 

The shader itself runs decently well, but it was implemented mainly for learning and as such should not be used in a production fully without further optimizations. The shader was also done mainly using [Acerola's video](https://youtu.be/8wOUe32Pt-E) explaination of the effect and the reasoning.

## Overview of Workings

### Downscaling
This step is done with the intention to accentuate the pixels, as a base for dithering more later. The downscaling is done by gpu sampling the resolution in steps of 2x reduction at a time and then back up again. A thing to notice is the texture sampler as it would decide what happens with the pixels when we downscale & upscale. For this project since we're trying to highlight the pixels, we're going to be using point filtering, taking the color of the nearest pixel when there's not enough / too much space. 

In the project, we're defining the amount of times we downscale with the variable downscaleSteps, each step being a downscale of 2x. For example, to downscale 4 times, we can go from 1028x1028 down to 514x514 to 257x257 and back up again. The command used is Graphics.Blit and a loop is ran two times the amount of the downscaleSteps, the first half is to downscale and the second half is to upscale back to the original resolution.

### Dithering

### Palette Swapping


### Sharpening



## Reflection and Improvements