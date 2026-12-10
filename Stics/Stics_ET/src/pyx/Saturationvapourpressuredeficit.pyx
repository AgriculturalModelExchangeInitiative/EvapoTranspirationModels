import numpy
from math import *

def model_saturationvapourpressuredeficit(float meanTemperature,
                                          float vapourPressure):
    """
    Saturation vapour pressure deficit
    Author: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    Reference: Alt, Jean (1978) Formules empiriques pour la Pression de saturation de la Vapeur d'eau, INRA; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 56 (dsat = get_dsat(tmoy, tpm)); get_dsat at utilities/climate/climate_utils.f90 l. 111-115; tvar at l. 71-76
    Institution: INRAE
    ExtendedDescription: Saturation vapour pressure deficit of the air, in mbar, from the STICS function get_dsat (utilities/climate/climate_utils.f90 l. 111-115): dsat = max(0, e_sat(T) - e_a), where e_sat is the same Alt (1978) tvar used for the slope and e_a is the measured vapour pressure. Two consequences matter for the AgMIP ET2 comparison. First, the deficit is computed at the mean daily temperature, not as the FAO-56 average of the deficits at Tmax and Tmin, which biases it low whenever the diurnal range is wide. Second, the floor at zero is active on saturated days and makes the aerodynamic term of the Penman formula vanish rather than go negative. The saturation vapour pressure is also returned, so a caller can recover the deficit convention it needs. Reported as VPD in the protocol, which asks for kPa: divide by 10.
    ShortDescription: Vapour pressure deficit of the air, floored at zero, as the STICS function get_dsat computes it. Reported as VPD in the AgMIP ET2 protocol, there in kPa (divide this output by 10).
    """

    cdef float saturationDeficit
    cdef float saturationVapourPressure
    saturationVapourPressure=tvar(meanTemperature)
    saturationDeficit=max(saturationVapourPressure - vapourPressure, 0.0)
    return  saturationDeficit, saturationVapourPressure



#%%CyML Model End%%

def tvar(float temperature):
    cdef float res_cyml 
    cdef float PI = 3.14159265
    cdef float DEGREES_PER_HALF_TURN = 180.0
    cdef float TVAR_SCALE = 6.1070
    cdef float TVAR_EXPONENT = 8.827
    cdef float TVAR_TEMPERATURE_DIVISOR = 3.0
    res_cyml=TVAR_SCALE * pow((1.0 + (sqrt(2.0) * sin(temperature / TVAR_TEMPERATURE_DIVISOR * (PI / DEGREES_PER_HALF_TURN)))), TVAR_EXPONENT)
    return res_cyml



