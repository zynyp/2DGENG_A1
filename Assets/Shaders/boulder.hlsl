float rand(float2 seed) {
    return frac(sin(dot(seed, float2(127.1f, 311.7f))) * 43758.5453f);
}

void boulder_float(
    float2 xy,

    float radius_hole_min,
    float radius_hole_max,

    float radius_spot_min,
    float radius_spot_max,

    float2 bounds_min,
    float2 bounds_max,

    float2 offset,

    float density_hole,
    float density_spot,

    float intensity_spot_min,
    float intensity_spot_max,
    
    float2 seed,

    out float intensity
) {
    float2 centerChosen;
    float radiusChosen;
    
    float valMin = 3.402823466e+38f; // practically infinite

    float2 bounds_size = bounds_max - bounds_min;
    
    const int nHoles = bounds_size[0] * bounds_size[1] * density_hole;
    for (int i = 0; i < nHoles; i++) {
        float v = float(i);
        
        float2 center = lerp(bounds_min, bounds_max, float2(
            rand(float2(v, 1.0f) * seed),
            rand(float2(v, 1.5f) * seed)
        )) - offset;
        
        float radius = lerp(radius_hole_min, radius_hole_max, rand(float2(v, 2.2f) * seed));
        
        float dist = distance(xy, center);
        
        float val = dist / radius; // normalize the distance with radius
        if (val < valMin) {
            valMin = val;

            centerChosen = center;
            radiusChosen = radius;
        }
    }
    
    float2 shineOffset = float2(0.05f, -0.075f);
    
    float holeRadius = 0.2f;
    float holeOutlineRadius = 0.25f;
    
    intensity = 0.7f;
    
    float intensityShine = distance(xy, centerChosen + shineOffset) / radiusChosen;
    intensity += step(intensityShine, holeRadius) * step(valMin, holeRadius) * 0.1f;
    intensity += step(holeRadius, valMin) * 0.15f;
    
    if (step(holeRadius, valMin) * step(valMin, holeOutlineRadius) == 1.0f) intensity = 1.0f;
    
    const int nSpotsBright = bounds_size[0] * bounds_size[1] * density_spot;
    for (int j = 0; j < nSpotsBright; j++) {
        if (valMin > holeOutlineRadius) {
            float v = float(j);
        
            float2 center = lerp(bounds_min, bounds_max, float2(
                rand(float2(v, 3.0f) * seed),
                rand(float2(v, 3.5f) * seed)
            )) - offset;
            
            float radius = lerp(radius_spot_min, radius_spot_max, rand(float2(v, 4.2f) * seed));
            
            float dist = distance(xy, center);
            float val = dist / radius; // normalize the distance with radius
 
            float intensitySpot = lerp(intensity_spot_min, intensity_spot_max, rand(float2(v, 4.3f) * seed));
            
            intensity += step(0.2, 1.0 - val) * intensitySpot;
        }
    }
    
    const int nSpotsDark = bounds_size[0] * bounds_size[1] * density_spot;
    for (int k = 0; k < nSpotsDark; k++) {
        if (valMin > holeOutlineRadius) {
            float v = float(k);
        
            float2 center = lerp(bounds_min, bounds_max, float2(
                rand(float2(v, 5.0f) * seed),
                rand(float2(v, 5.5f) * seed)
            )) - offset;
            
            float radius = lerp(radius_spot_min, radius_spot_max, rand(float2(v, 6.2f) * seed));
            
            float dist = distance(xy, center);
            float val = dist / radius; // normalize the distance with radius
 
            float intensitySpot = lerp(intensity_spot_min, intensity_spot_max, rand(float2(v, 6.3f) * seed));
            
            intensity -= step(0.2, 1.0 - val) * intensitySpot;
        }
    }
}
