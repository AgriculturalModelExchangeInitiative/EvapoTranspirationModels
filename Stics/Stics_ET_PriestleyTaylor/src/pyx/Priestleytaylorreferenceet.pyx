import numpy
from math import *

def model_priestleytaylorreferenceet(float equilibriumEvaporation,
                                     float alphaPT):
    """
    Priestley-Taylor reference evapotranspiration
    Author: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    Reference: Priestley C.H.B. & Taylor R.J. (1972) Mon. Weather Rev. 100, 81-92; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: initializations/iniclim.f90 l. 469 (etp_PT_day = eeq * P_alphapt) and l. 480-483 (clamp to 0); the P_codeetp == ETP_PT branch is l. 471-484
    Institution: INRAE
    ExtendedDescription: None
    ShortDescription: None
    """

    cdef float referenceEvapotranspiration
    referenceEvapotranspiration=priestley_taylor_from_equilibrium(equilibriumEvaporation, alphaPT)
    return  referenceEvapotranspiration



#%%CyML Model End%%

def priestley_taylor_from_equilibrium(float equilibrium_evaporation,
         float alpha_pt):
    cdef float res_cyml 
    res_cyml=max(equilibrium_evaporation * alpha_pt, 0.0)
    return res_cyml



