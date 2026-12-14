# Shaders_And_Effects

This repo is a collection of my shader effects and graphics programming projects that I've created / been creating. This is done with the desire to learn more about graphics programming, shader programming, GPU performance, and parallel programming in some cases. Most of these are inspired by [Acerola](https://www.youtube.com/@Acerola_t) and his videos are also where I got my explaination to program and make these effects.

## Chromatic Abberation

The single pass shader is meant to replicate the chromatic abberation effect that happens on cameras with faulty lenses, where all the colors aren't focused into one spot, leading to separation of colors at edges. The version is limited in which direction it allows you to offset the color channel, but allows for changes in intensity, hardness, focal offset, and radius. 

![chromatic_abberation_output_1][ca_output_1]
![chromatic_abberation_output_2][ca_output_2]

## Kuwahara Filter

The Kuwahara shader was originally meant to be a denoiser, but with the kernel (both due to the shape and the weight calculation), the algorithm, leads to blocks of solid colors, which while isn't good for denoising, does surprisingly fit for a painterly aesthetic. The project folder includes the original Kuwahara filter version (uses a square kernel and even weighting), the generalized filter (has a circular kernel and gaussian weighting), and the anisotropic version (which has a circular kernel that can stretch depending on the structure tensor and an approximation of the gaussian, which leads to improved performance).  

![Kuwahara filter Output 1 on model image][kuwahara_output_hair_1]
![Kuwahara filter Output 2 on model image][kuwahara_output_hair_2]

## Quantization Dithering

This effect is meant to take a scene / 3D model and apply Bayer dithering for a pixel art look. The shader itself actually includes a dithering pass, a downsample pass, and the dithering itself, with the option to swap the color palette.

![unfiltered view of model (Solid Snake)][unfiltered_model_snake]
![model after the shader is applied][complete_filter_snake]

## Vignette

Vignette is to create a gradiation towards black / darker colors around the edge of the screen, or the more you go from the center of the screen. The current implementation supports changing the parameters of the effect: intensity, roundness and smoothness (both of which affects the vignette shape), the color, and the offset of the vignette. 

![unfiltered view][unfiltered_vignette_view]
![vignette applied view][vignette_view]


[ca_output_1]: https://github.com/QuanTrLe/Shaders_And_Effects/blob/main/Assets/Effects/Chromatic_Abberation/Images/ca_output_1.png "Unfiltered scene view and Chromatic Abberation applied"
[ca_output_2]: https://github.com/QuanTrLe/Shaders_And_Effects/blob/main/Assets/Effects/Chromatic_Abberation/Images/ca_output_1.png "Chromatic Abberation applied with double intensity, then with double intensity and half hardness"

[kuwahara_output_hair_1]: https://github.com/QuanTrLe/Shaders_And_Effects/blob/main/Assets/Effects/Kuwahara_Filter/Images/kuwahara_output_hair_1.png "Unfiltered image of hair model and the basic version of the Kuwahara filter applied"
[kuwahara_output_hair_2]: https://github.com/QuanTrLe/Shaders_And_Effects/blob/main/Assets/Effects/Kuwahara_Filter/Images/kuwahara_output_hair_2.png "Image with the Generalized Kuwahara filter applied, then the Anisotropic Kuwahara filter version applied"

[unfiltered_vignette_view]: https://github.com/QuanTrLe/Shaders_And_Effects/blob/main/Assets/Effects/Vignette/Images/unfiltered_view.png "unfiltered scene view"
[vignette_view]: https://github.com/QuanTrLe/Shaders_And_Effects/blob/main/Assets/Effects/Vignette/Images/vignette_view.png "scene view with vignette applied"

[unfiltered_model_snake]: https://github.com/QuanTrLe/Shaders_And_Effects/blob/main/Assets/Effects/Quantization_Dithering/Images/unfiltered_model_snake.png "unfiltered view of model (Solid Snake)"
[complete_filter_snake]: https://github.com/QuanTrLe/Shaders_And_Effects/blob/main/Assets/Effects/Quantization_Dithering/Images/complete_filter_snake.png "model after the shader is applied"