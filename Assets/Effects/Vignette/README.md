# Vignette

## Summary
This shader is meant to emulate the vignette effect of a camera, darkening the edges of the screen, or generally depending on the distance betwen the pixel and the center of the screen. This is done in other to bring the parts in the center of the camera more into focus, but can also be done for other effects, such as decreasing motion sickness in VR.

This video was done using [Acerola's short](https://youtube.com/shorts/RnwPPHGMowI) on the subject, as well as [his code on his github](https://github.com/GarrettGunnell/Post-Processing/tree/main/Assets/Vignette) as guidance.

![unfiltered view][unfiltered_vignette_view]
![vignette applied view][vignette_view]

## Overview of Workings

The darkness of the pixel is mainly determined by the distance of the pixel from the center of the screen. For this, we use the uv coordinate of the pixel and compare it to (0.5, 0.5), which is the center, and subtract them to get the distance of how far the pixel is. This distance is then essentially inverted (because we want to darken the further pixels, not the closer ones), then take the absolute value (or magnitude of the distance vector) for how strong the vignette should be. The strength of the effect would then be the interpolation factor between the pixel's color and the vignette effect color.

What's described above would lead to a pretty satisfactory basic version of the vignette filter. However, an issue still exists with it in that the vignette is more of a circular shape around the screen. This is why there are variables in the shader, primarily _Roundness, in order to manage the shape of the vignette effect, as well as other aspects, such as the strength / gradient of the effect (how fast it darkens), how much offset the vignette is from the screen, and what color the vignette would be (black as default but pink is cute too).

## Reflection and Improvements


[unfiltered_vignette_view]: https://github.com/QuanTrLe/Shaders_And_Effects/blob/main/Assets/Effects/Vignette/Images/unfiltered_view.png "unfiltered scene view"
[vignette_view]: https://github.com/QuanTrLe/Shaders_And_Effects/blob/main/Assets/Effects/Vignette/Images/vignette_view.png "scene view with vignette applied"