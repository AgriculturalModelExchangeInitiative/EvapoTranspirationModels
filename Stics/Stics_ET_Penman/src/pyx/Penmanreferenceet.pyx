import numpy
from math import *

def model_penmanreferenceet(float netRadiation,
                            float latentHeat,
                            float slopeVapourPressure,
                            float psychrometricConstant,
                            float saturationDeficit,
                            float windSpeed):
    """
    Penman reference evapotranspiration
    Author: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 71 (etpp) and l. 73 (clamp to 0)
    Institution: INRAE
    ExtendedDescription: None
    ShortDescription: None
    """

    cdef float referenceEvapotranspiration
    referenceEvapotranspiration=penman_from_intermediates(netRadiation, latentHeat, slopeVapourPressure, psychrometricConstant, saturationDeficit, windSpeed)
    return  referenceEvapotranspiration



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



