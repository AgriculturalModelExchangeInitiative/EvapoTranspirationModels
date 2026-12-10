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
    ExtendedDescription: Equilibrium evaporation, in mm d-1, the radiative part of the Penman partition taken alone: eeq = delt / (delt + gamma) * Rn, the last line of the STICS function calceeq (utilities/climate/calceeq.f90 l. 38). It is the evaporation that a large, wet, uniform surface would sustain if the air passing over it were in equilibrium with it, so that the aerodynamic term vanishes; Priestley and Taylor observed that real evaporation from such a surface exceeds it by a roughly constant factor, which is the alpha applied downstream. The net radiation entering here is already a water depth, so no division by a latent heat occurs in this component. Because gamma is built from a fixed atmospheric pressure and delt from the mean daily temperature alone, this output depends on the weather only through temperature and global radiation: no humidity, no wind.
    ShortDescription: Equilibrium evaporation, the radiative part of the Penman partition, as the STICS function calceeq computes it.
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



