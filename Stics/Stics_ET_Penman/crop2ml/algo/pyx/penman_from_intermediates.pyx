#%%CyML Model End%%

def penman_from_intermediates(float net_radiation,
         float latent_heat,
         float slope,
         float psychrometric_constant,
         float saturation_deficit,
         float wind_speed):
    cdef float res_cyml 
    res_cyml=net_radiation / latent_heat * slope / (slope + psychrometric_constant) + (psychrometric_constant / (slope + psychrometric_constant) * (0.26 * (1.0 + (0.54 * wind_speed))) * saturation_deficit)
    res_cyml=max(res_cyml, 0.0)
    return res_cyml
