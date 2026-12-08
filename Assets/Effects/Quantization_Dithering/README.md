# Color Quantization & Dithering

## Summary
This shader is a combination of mainly two different effects (downsampling and dithering) in order to take a 3D model / scene and make it look pixel art-esque. The shader also includes toggleable options for color swapping when dithering and a pass of sharpening pass afterwards. The sharpening pass is done in order to preserve details of models and especially visually busy scenes like a field of grass. 

The order of passes are: Sharpening --> Downsampling --> Dithering --> Color Palette Swap

The shader itself runs decently well, but it was implemented mainly for learning and as such should not be used in a production fully without further optimizations. The shader was also done mainly using [Acerola's video](https://youtu.be/8wOUe32Pt-E) explaination of the effect and the reasoning.

![unfiltered view of model (Solid Snake)][unfiltered_model_snake]
![model after the shader is applied][complete_filter_snake]

## Overview of Workings

### Downscaling
This step is done with the intention to accentuate the pixels, as a base for dithering more later. The downscaling is done by gpu sampling the resolution in steps of 2x reduction at a time and then back up again. A thing to notice is the texture sampler as it would decide what happens with the pixels when we downscale & upscale. For this project since we're trying to highlight the pixels, we're going to be using point filtering, taking the color of the nearest pixel when there's not enough / too much space. 

In the project, we're defining the amount of times we downscale with the variable downscaleSteps, each step being a downscale of 2x. For example, to downscale 4 times, we can go from 1028x1028 down to 514x514 to 257x257 and back up again. The command used is Graphics.Blit and a loop is ran two times the amount of the downscaleSteps, the first half is to downscale and the second half is to upscale back to the original resolution.

![model after being downsampled using the GPU (point filter), with resolution reductions of 2x, 4x, 8x][downsample_snake]

### Dithering
The dithering that is used in this project is [Bayer Dithering / Ordered Dithering](https://en.wikipedia.org/wiki/Ordered_dithering). There are 3 levels of the dithering map included, 2x2, 4x4, and 8x8. You can try changing it with the variable bayerLevel, which is set at 4x4 (or 1 and the other two options being 0 and 2) for being a middle of the road option. As for which map to use, I believe it's best for each case and what feeling you are going for, the 2x2 tend to lead to harsher / more accentuated colors since you are doing less dithering and thus less tones. Meanwhile, the 8x8 is better at preserving details and natural shades but it might be too detailed for what you want it to look like. In this comparison I used a downsampling of 2, which makes it so that the difference between the maps not too noticeable (the pattern aside), but the effects are more noticeable when you do downsampling of 4 or more.

The dithering is done by getting the on screen position of the pixel (multiplying the x and y of the uv with the screen width and height). After that, we get the bayer value for that position (can technically be calculated runtime but this is stored beforehand). The normalized value (in the range of -0.5 to 0.5) is the noise that's added to the pixel value. For this we can multiply it by a spread value, which controls how much the noise spreads the color. This may also somewhat affect the brightness due to the effects between smaller and bigger maps discussed above.

The color of the pixel is then decided by the floor of noise added pixel color * (number of colors - 1) + 0.5 divided by (number of colors - 1). This essentially makes the pixel change into the nearest neighboring color. For example, in a case where we have 2 colors (black and white), then all pixel color values >= 0.5 will turn white and the others will turn black. As for the amount of colors in total, its the amount of colors in each channel (rgb) multiplied with each other. For example, if we have 2 colors in each channel then the total amount would be 8. Currently the amount of colors available in each channel can be set with a slider, with the default being 6 since that's how many colors I had for the palette for the palette swapping in the next section, leading to a total of 216 colors possible.

![model after being dithered with 2x downsampling, with bayer maps of 2x2, 4x4, 8x8][dither_snake]

### Palette Swapping

The palette / color swapping is done specifically using the greyscale value of the pixel. If you have a greyscale value, then the value of the pixel would go from 0 to 1, a range that could be divided into sections of colors substituted in. Take for example, if you have a 4 color palette going from dark to light, you can have the first color be equivalent to pixel greyscale values of 0 - 0.25, the second color with 0.25 - 0.5, the third color with 0.5 - 0.75, and the final color of course being 0.75 - 1.

This approach technically works for any amount of colors you want to add or use in your color palette. Currently, the implementation of the palette swapping customization in this project only allows for up to 8 colors in the palette maximum, with the palette being able to be set on runtime. The array of palette colros is set every image render and the shader then calculates how many colors are actually set (maximum of 8), and will start swapping the pixels afterwards. The greyscale value of the pixel is accordingly calculated and the appropriate color is chosen (by iterating from the lowest value color up). However, for better performance, it is better to move the calculation of how many colors there are in the palette swapping array out of the runtime instead. The colors in the palette is available for changing in the editor using the paletteColors array.  

![model with color swap after downsampled by 2x and dithered using the 4x4 map][palette_swap_snake]

### Sharpening

Sharpening is an extra effect added on the first pass in order to preserve details in especially detail busy scenes. The effect and the way to achieve it is a simple sharpening kernel and a pass. Currently there isnt a visually busy scene like a grass field in this project compilation yet, but the effect should be clear enough even with the 3D model of Snake itself. The sharpening strength is also changeable on runtime using the editor, but I've let it as 1 as is to avoid interferring with the brightness of the surrounding scene / background as well.

![model with sharpening as first pass of filter][complete_filter_snake]


## Reflection and Improvements

Overall I feel quite happy with my performance and process in making this shader. That said, I still need to revise and add images of the outputs into the readme as well. Oh yeah I also need to beautify the md a bit too, as well as label the images properly instead of jsut saying alt text.

[unfiltered_model_snake]: https://github.com/QuanTrLe/Shaders_And_Effects/blob/main/Assets/Effects/Quantization_Dithering/Images/unfiltered_model_snake.png "unfiltered view of model (Solid Snake)"
[complete_filter_snake]: https://github.com/QuanTrLe/Shaders_And_Effects/blob/main/Assets/Effects/Quantization_Dithering/Images/complete_filter_snake.png "model after the shader is applied"
[downsample_snake]: https://github.com/QuanTrLe/Shaders_And_Effects/blob/main/Assets/Effects/Quantization_Dithering/Images/downsample_snake.png "model after being downsampled using the GPU (point filter), with resolution reductions of 2x, 4x, 8x"
[dither_snake]: https://github.com/QuanTrLe/Shaders_And_Effects/blob/main/Assets/Effects/Quantization_Dithering/Images/dither_snake.png "model after being dithered with 2x downsampling, with bayer maps of 2x2, 4x4, 8x8"
[palette_swap_snake]: https://github.com/QuanTrLe/Shaders_And_Effects/blob/main/Assets/Effects/Quantization_Dithering/Images/palette_swap_snake.png "model with color swap after downsampled by 2x and dithered using the 4x4 map"