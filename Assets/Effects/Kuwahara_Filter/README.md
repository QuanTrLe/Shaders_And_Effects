# Kuwahara_Filter

## Summary
This filter was my first project at graphcis programming in order to learn what it is and also how to do it. I have had experience working with OpenGL before at this point and basic knowledge of what shaders do, as well as the stages of the rendering pipeline. I also had experience making some rudimentary shaders that makes use of base concepts like point and line rendering, as well as implementing techniques such as lighting and ray tracing, on said API. However, I didn't have any project I could call my own at that point, and this was my first concept that fascinated me with the field, so I thought, why not start with this, especially when I have such a great resrouce like Acerola's video on it?

As for the project itself, when I was doing this, it was it's own project and I have a separate [github repo](https://github.com/QuanTrLe/Kuwahara_Filter) for it. However, as I was finishing it, I started to realize that I will also be doing many other filters and shaders as well, and that having different repos will be a lot of duplicated content and also a lot of disorganization as well. So I added the content of that repo here in order to centralize it.

![Kuwahara filter Output 1 on model image][kuwahara_output_hair_1]
![Kuwahara filter Output 2 on model image][kuwahara_output_hair_2]

## Overview of Workings
This section will be brief as I already had a detailed version on the [github repo for this project](https://github.com/QuanTrLe/Kuwahara_Filter). Essentially, the filter works by looking at clusters of pixels around the pixel we're processing. The most basic version of this filter works by using quardrants around the pixel being inspected and takes the average color of the quardrant with the lowest standard deviation in color. This leads to a painterly effect with square clusters of colors after processing and this is what fascinated me with this filter.

For the more advanced version, the generalized one (also counting the optimized version of the generalized version) and the anisotropic one, they improve the effect by changing up the kernel of the pixels being calculated around the pixel we're trying to get the color for. The generalized version improves it by having 8 sectors and a circular kernel instead, as well as using gaussian weighting. For the anisotropic version, the filter also skews the kernel so that the filter adapts better for finer details such as hair. 


## Reflection and Improvements
For the optimized generalized version, the filter was meant to use polynomial approximation instead of gaussian weighting since it's much faster. However it seems there is something wrong with my version since the effect seems to be much lighter compared to the base generalized version. 

Outside of that, it might be due to my weakness in the math department or my inexperience in graphcis / shaders programming, but I had to rely quite a bit on [Acerola's examples of code](https://github.com/GarrettGunnell/Post-Processing/tree/main/Assets/Kuwahara%20Filter) to fix my bugs in the later versions, or even to understand the math going on behind the filter, despite it being explained in his videos already. I still managed to learn a lot through this project, but I would prefer it if I didn't need to rely so much on his released code.

![Kuwahara filter Output on Green Knight image][kuwahara_output_mask]

[kuwahara_output_hair_1]: https://github.com/QuanTrLe/Shaders_And_Effects/blob/main/Assets/Effects/Kuwahara_Filter/Images/kuwahara_output_hair_1.png "Unfiltered image of hair model and the basic version of the Kuwahara filter applied"
[kuwahara_output_hair_2]: https://github.com/QuanTrLe/Shaders_And_Effects/blob/main/Assets/Effects/Kuwahara_Filter/Images/kuwahara_output_hair_2.png "Image with the Generalized Kuwahara filter applied, then the Anisotropic Kuwahara filter version applied"
[kuwahara_output_mask]: https://github.com/QuanTrLe/Shaders_And_Effects/blob/main/Assets/Effects/Kuwahara_Filter/Images/kuwahara_output_mask.png "Image from the movie Green Knight (2021) with the 3 Kuwahara filter versions applied"