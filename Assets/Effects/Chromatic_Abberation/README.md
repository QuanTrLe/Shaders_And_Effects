# Chromatic Abberation

## Summary
This shader is meant to emulate the chromatic abberation effect that happens on camera when the lens fail to focus all colors to the same point, leading to edges having color separation, having an outline of a solid color, and blurrier images in extreme cases. This effect is often used for a dreamier feeling, or to create a moment of impact (like an explosion or being damaged), but it can be disorientating if the effect is too extreme, and as such should be used in morderation.

This project I made shifts the color using the rgb channels specifically, and was done based on the [chromatic abberation wiki](https://en.wikipedia.org/wiki/Chromatic_aberration), [an Acerola's short](https://youtube.com/shorts/mWUjGaduj4o), and I also looked at [his version on github](https://github.com/GarrettGunnell/Post-Processing/tree/main/Assets/Chromatic%20Aberration) afterwards to add any details I missed / could improve on. 

![chromatic_abberation_output_1][ca_output_1]
![chromatic_abberation_output_2][ca_output_2]

## Overview of Workings

The shader works mainly off the uv coordinates of the pixel. By having the offset data of each color channel (set manually from the editor and passed to the shader), we can calculate the red, green, and blue value of the shifted channel and set the current pixel's color data to those channel. The amount of this shift is also calculated using the _MainTex_TexelSize as well for consistency. For example, if the rgb offsets are -2, 3, and 1 correspondingly, then the color value will have the red value of the texel -2x and -2y away, 3 for green, and 1 for blue.

Chromatic abberation is also meant to have a stronger effects the more you get to the edge however, which is why there are calculations for the distance (from the center of the screen) and the intensity from the distance data in the fragment shader. There are also variables to which you can change from the editor such as controlling the center position for the chromatic abberation to calculate from. However, for this extension of the effect I had to graft in parts of Acerola's code, some of which I am still a bit puzzled over. 

## Reflection and Improvements

This project was simila to vignette, where it was a fun and quick project to do. However, also similar to that is that I also had / still have a bit of trouble understanding the math behind the intensity calculations. I understand that it is meant for dropoff distance from the center, but there's something about it I still can't place my hands upon. I feel that this is due to my full understanding of the effect and how it would be affected by the focal lense in real life (hence the focal offset and radius variables)

Also, another glaring part in this project is only being able to shift the color offset by both x and y, which I'm not entirely sure how realistic that is, and is something that I need to recheck.

Still, I'm glad that I've done this project and I'll return to reappraise my comprehension of the math, as well as the x and y offset issue. 

[ca_output_1]: https://github.com/QuanTrLe/Shaders_And_Effects/blob/main/Assets/Effects/Chromatic_Abberation/Images/ca_output_1.png "Unfiltered scene view and Chromatic Abberation applied"
[ca_output_2]: https://github.com/QuanTrLe/Shaders_And_Effects/blob/main/Assets/Effects/Chromatic_Abberation/Images/ca_output_1.png "Chromatic Abberation applied with double intensity, then with double intensity and half hardness"