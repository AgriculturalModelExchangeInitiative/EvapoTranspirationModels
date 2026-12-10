#%%CyML Model End%%

def penman_from_intermediates(float net_radiation,
         float latent_heat,
         float slope,
         float psychrometric_constant,
         float saturation_deficit,
         float wind_speed):
    cdef float res_cyml 
    cdef float WIND_FUNCTION_OFFSET = 0.26
    cdef float WIND_FUNCTION_SLOPE = 0.54
    res_cyml=net_radiation / latent_heat * slope / (slope + psychrometric_constant) + (psychrometric_constant / (slope + psychrometric_constant) * (WIND_FUNCTION_OFFSET * (1.0 + (WIND_FUNCTION_SLOPE * wind_speed))) * saturation_deficit)
    res_cyml=max(res_cyml, 0.0)
    return res_cyml
