import numpy
from math import *

def model_slopesaturationvapourpressure(float meanTemperature):
    """
    Slope of the saturation vapour pressure curve
    Author: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    Reference: Alt, Jean (1978) Formules empiriques pour la Pression de saturation de la Vapeur d'eau, INRA; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calceeq.f90 l. 32 and utilities/climate/calpenman.f90 l. 54 (delt = tvar(t+0.5) - tvar(t-0.5)); tvar at utilities/climate/climate_utils.f90 l. 71-76; degrees_to_rad at utilities/math_utils.f90 l. 8-11
    Institution: INRAE
    ExtendedDescription: None
    ShortDescription: None
    """

    cdef float slopeVapourPressure
    slopeVapourPressure=tvar(meanTemperature + 0.5) - tvar(meanTemperature - 0.5)
    return  slopeVapourPressure



#%%CyML Model End%%

def tvar(float temperature):
    cdef float res_cyml 
    res_cyml=6.1070 * pow((1.0 + (sqrt(2.0) * sin(temperature / 3.0 * (3.14159265 / 180.0)))), 8.827)
    return res_cyml



