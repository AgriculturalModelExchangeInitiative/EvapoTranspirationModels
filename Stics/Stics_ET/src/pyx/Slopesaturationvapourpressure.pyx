import numpy
from math import *

def model_slopesaturationvapourpressure(float meanTemperature):
    """
    Slope of the saturation vapour pressure curve
    Author: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    Reference: Alt, Jean (1978) Formules empiriques pour la Pression de saturation de la Vapeur d'eau, INRA; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calceeq.f90 l. 32 and utilities/climate/calpenman.f90 l. 54 (delt = tvar(t+0.5) - tvar(t-0.5)); tvar at utilities/climate/climate_utils.f90 l. 71-76; degrees_to_rad at utilities/math_utils.f90 l. 8-11
    Institution: INRAE
    ExtendedDescription: Slope of the saturation vapour pressure curve, in mbar degC-1. STICS does not differentiate its saturation vapour pressure function analytically: it takes the centred finite difference delt = tvar(T + 0.5) - tvar(T - 0.5) over one degree, identically in utilities/climate/calceeq.f90 l. 32 and utilities/climate/calpenman.f90 l. 54. The underlying tvar (utilities/climate/climate_utils.f90 l. 71-76) is the Alt (1978) INRA empirical form e_sat(T) = 6.1070 * (1 + sqrt(2) * sin(rad(T / 3)))**8.827, not Magnus or Tetens, so both the slope and its temperature dependence differ slightly from the FAO-56 expression that most other AgMIP ET2 platforms use. The one-degree difference quotient is itself a small approximation of the derivative, second order in the step, and is reproduced here as coded rather than improved. Reported as SLOPE in the protocol, which asks for kPa degC-1: divide by 10.
    ShortDescription: Slope of the saturation vapour pressure curve, obtained as a centred finite difference over one degree rather than as the analytical derivative. Reported as SLOPE in the AgMIP ET2 protocol, there in kPa degC-1 (divide this output by 10).
    """

    cdef float slopeVapourPressure
    cdef float SLOPE_HALF_INTERVAL = 0.5
    slopeVapourPressure=tvar(meanTemperature + SLOPE_HALF_INTERVAL) - tvar(meanTemperature - SLOPE_HALF_INTERVAL)
    return  slopeVapourPressure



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



