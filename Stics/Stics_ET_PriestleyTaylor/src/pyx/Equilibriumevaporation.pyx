import numpy
from math import *

def model_equilibriumevaporation(float slopeVapourPressure,
                                 float psychrometricConstant,
                                 float netRadiationEquivalentEvaporation):
    """
    Equilibrium evaporation
    Author: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    Reference: Priestley C.H.B. & Taylor R.J. (1972) Mon. Weather Rev. 100, 81-92; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calceeq.f90 l. 38 (val = delt / (delt + gamma) * rnet)
    Institution: INRAE
    ExtendedDescription: None
    ShortDescription: None
    """

    cdef float equilibriumEvaporation
    equilibriumEvaporation=equilibrium_from_intermediates(slopeVapourPressure, psychrometricConstant, netRadiationEquivalentEvaporation)
    return  equilibriumEvaporation



#%%CyML Model End%%

def equilibrium_from_intermediates(float slope,
         float psychrometric_constant,
         float net_radiation):
    cdef float res_cyml 
    res_cyml=slope / (slope + psychrometric_constant) * net_radiation
    return res_cyml



