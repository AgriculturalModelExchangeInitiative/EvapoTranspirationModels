import numpy
from math import *

def model_saturationvapourpressuredeficit(float meanTemperature,
                                          float vapourPressure):
    """
    Saturation vapour pressure deficit
    Author: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    Reference: Alt, Jean (1978) Formules empiriques pour la Pression de saturation de la Vapeur d'eau, INRA; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 56 (dsat = get_dsat(tmoy, tpm)); get_dsat at utilities/climate/climate_utils.f90 l. 111-115; tvar at l. 71-76
    Institution: INRAE
    ExtendedDescription: None
    ShortDescription: None
    """

    cdef float saturationDeficit
    cdef float saturationVapourPressure
    saturationVapourPressure=tvar(meanTemperature)
    saturationDeficit=max(saturationVapourPressure - vapourPressure, 0.0)
    return  saturationDeficit, saturationVapourPressure



#%%CyML Model End%%

def tvar(float temperature):
    cdef float res_cyml 
    res_cyml=6.1070 * pow((1.0 + (sqrt(2.0) * sin(temperature / 3.0 * (3.14159265 / 180.0)))), 8.827)
    return res_cyml



