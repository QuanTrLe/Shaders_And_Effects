# Color Quantization & Dithering

## Summary
This shader is a combination of mainly two different effects (downsampling and dithering) in order to take a 3D model / scene and make it look pixel art-esque. The shader also includes toggleable options for color swapping when dithering and a pass of sharpening pass afterwards. The sharpening pass is done in order to preserve details of models and especially visually busy scenes like a field of grass. 

The shader itself runs decently well, but it was implemented mainly for learning and as such should not be used in a production fully without further optimizations. The shader was also done mainly using [Acerola's video](https://youtu.be/8wOUe32Pt-E) explaination of the effect and the reasoning.

## Overview of Workings

### Downscaling
This step is done with the intention to accentuate the pixels, as a base for dithering more later. The downscaling is done by gpu sampling the resolution in steps of 2x reduction at a time and then back up again. A thing to notice is the texture sampler as it would decide what happens with the pixels when we downscale & upscale. For this project since we're trying to highlight the pixels, we're going to be using point filtering, taking the color of the nearest pixel when there's not enough / too much space. 

In the project, we're defining the amount of times we downscale with the variable downscaleSteps, each step being a downscale of 2x. For example, to downscale 4 times, we can go from 1028x1028 down to 514x514 to 257x257 and back up again. The command used is Graphics.Blit and a loop is ran two times the amount of the downscaleSteps, the first half is to downscale and the second half is to upscale back to the original resolution.

### Dithering
The dithering that is used in this project is [Bayer Dithering / Ordered Dithering](https://en.wikipedia.org/wiki/Ordered_dithering). There are 3 levels of the dithering map included, 2x2, 4x4, and 8x8. You can try changing it with the variable bayerLevel, which is set at 4x4 (or 1 and the other two options being 0 and 2) for being a middle of the road option. As for which map to use, I believe it's best for each case and what feeling you are going for, the 2x2 tend to lead to harsher / more accentuated colors since you are doing less dithering and thus less tones. Meanwhile, the 8x8 is better at preserving details and natural shades but it might be too detailed for what you want it to look like.

The dithering is done by getting the on screen position of the pixel (multiplying the x and y of the uv with the screen width and height). After that, we get the bayer value for that position (can technically be calculated runtime but this is stored beforehand). The normalized value (in the range of -0.5 to 0.5) is the noise that's added to the pixel value. For this we can multiply it by a spread value, which controls how much the noise spreads the color. This may also somewaht affect the brightness due to the effects between smaller and bigger maps discussed above.

The color of the pixel is then decided by the floor of noise added pixel color * (number of colors - 1) + 0.5 divided by (number of colors - 1). This essentially makes the pixel change into the nearest neighboring color. For example, in a case where we have 2 colors (black and white), then all pixel color values >= 0.5 will turn white and the others will turn black. As for the amount of colors in total, its the amount of colors in each channel (rgb) multiplied with each other. For example, if we have 2 colors in each channel then the total amount would be 8. Currently the amount of colors available in each channel can be set with a slider, with the default being 6 since that's how many colors I had for the palette for the palette swapping in the next section.

### Palette Swapping


### Sharpening



## Reflection and Improvements