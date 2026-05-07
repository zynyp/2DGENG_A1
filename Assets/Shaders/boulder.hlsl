float rand(float2 seed) {
    return frac(sin(dot(seed, float2(127.1f, 311.7f))) * 43758.5453f);
}

void boulder_float(float2 xy, float radius_hole_min, float radius_hole_max, float radius_spot_min, float radius_spot_max, float2 bounds_min, float2 bounds_max, float density_hole, float density_spot, float intensity_spot_min, float intensity_spot_max, out float intensity) {
    float valMin = 3.402823466e+38f; // practically infinite

    float2 bounds_size = bounds_max - bounds_min;
    
    const int nHoles = bounds_size[0] * bounds_size[1] * density_hole;
    for (int i = 0; i < nHoles; i++) {
        float fI = float(i);
        
        float2 center = lerp(bounds_min, bounds_max, float2(
            rand(float2(fI, 1.0f)),
            rand(float2(fI, 1.5f))
        ));
        
        float radius = lerp(radius_hole_min, radius_hole_max, rand(float2(fI, 2.2f)));
        
        float dist = distance(xy, center);
        
        float val = dist / radius; // normalize the distance with radius
        if (val < valMin) valMin = val;
    }
    
    intensity = 0.4f;
    
    intensity += step(0.2f , valMin) *  0.25f;
    intensity += step(0.3f , valMin) *  0.15f;
    intensity += step(0.35f, valMin) *  0.2f ;
    intensity += step(0.4f , valMin) * -0.15f;
    
    const int nSpotsBright = bounds_size[0] * bounds_size[1] * density_spot;
    for (int j = 0; j < nSpotsBright; j++) {
        if (valMin > 0.4) {
            float fI = float(j);
        
            float2 center = lerp(bounds_min, bounds_max, float2(
                rand(float2(fI, 3.0f)),
                rand(float2(fI, 3.5f))
            ));
            
            float radius = lerp(radius_spot_min, radius_spot_max, rand(float2(fI, 4.2f)));
            
            float dist = distance(xy, center);
            float val = dist / radius; // normalize the distance with radius
 
            float intensitySpot = lerp(intensity_spot_min, intensity_spot_max, rand(float2(fI, 4.3f)));
            
            intensity += step(0.2, 1.0 - val) * intensitySpot;
        }
    }
    
    const int nSpotsDark = bounds_size[0] * bounds_size[1] * density_spot;
    for (int k = 0; k < nSpotsDark; k++) {
        if (valMin > 0.4) {
            float fI = float(k);
        
            float2 center = lerp(bounds_min, bounds_max, float2(
                rand(float2(fI, 5.0f)),
                rand(float2(fI, 5.5f))
            ));
            
            float radius = lerp(radius_spot_min, radius_spot_max, rand(float2(fI, 6.2f)));
            
            float dist = distance(xy, center);
            float val = dist / radius; // normalize the distance with radius
 
            float intensitySpot = lerp(intensity_spot_min, intensity_spot_max, rand(float2(fI, 4.3f)));
            
            intensity -= step(0.2, 1.0 - val) * intensitySpot;
        }
    }
}
