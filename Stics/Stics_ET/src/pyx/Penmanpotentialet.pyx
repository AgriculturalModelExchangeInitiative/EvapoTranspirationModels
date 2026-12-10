import numpy
from math import *

def model_penmanpotentialet(float netRadiation,
                            float latentHeat,
                            float slopeVapourPressure,
                            float psychrometricConstant,
                            float saturationDeficit,
                            float windSpeed):
    """
    Penman potential evapotranspiration
    Author: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 71 (etpp) and l. 73 (clamp to 0)
    Institution: INRAE
    ExtendedDescription: Potential evapotranspiration after Penman (1948), in mm d-1, as the sum of a radiative and an aerodynamic term weighted by delt / (delt + gamma), then floored at zero (utilities/climate/calpenman.f90 l. 71 and l. 73). STICS keeps the classical Penman wind function 0.26 * (1 + 0.54 * u2) of the 1948 paper rather than the FAO-56 form 900 / (T + 273) * u2, and introduces no surface resistance: this is a potential evaporative demand, not a reference-crop ET0, and neither plant height, nor LAI, nor canopy resistance enters it. STICS names the result etpp and documents it as Potential evapotranspiration as given by Penman formula. The wind speed is used at whatever height it was measured; STICS applies no logarithmic height correction in this path, although the variable it reads is named tvent2m. The floor at zero is reached on cold overcast days when the Brunt longwave loss exceeds the absorbed shortwave. ALPHA does not appear in this formulation, so the three protocol ALPHA levels give identical results for this module. AgMIP ET2 module code STPXXX.
    ShortDescription: Penman potential evapotranspiration, the STICS P_codeetp = 2 path, floored at zero. AgMIP ET2 module code STPXXX.
    """

    cdef float potentialEvapotranspiration
    potentialEvapotranspiration=penman_from_intermediates(netRadiation, latentHeat, slopeVapourPressure, psychrometricConstant, saturationDeficit, windSpeed)
    return  potentialEvapotranspiration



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



