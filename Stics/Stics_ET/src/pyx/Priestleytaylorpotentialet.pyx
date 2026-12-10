import numpy
from math import *

def model_priestleytaylorpotentialet(float equilibriumEvaporation,
                                     float alphaPT):
    """
    Priestley-Taylor potential evapotranspiration
    Author: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    Reference: Priestley C.H.B. & Taylor R.J. (1972) Mon. Weather Rev. 100, 81-92; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: initializations/iniclim.f90 l. 469 (etp_PT_day = eeq * P_alphapt) and l. 480-483 (clamp to 0); the P_codeetp == ETP_PT branch is l. 471-484
    Institution: INRAE
    ExtendedDescription: Potential evapotranspiration after Priestley and Taylor, in mm d-1, as the one multiplication tetp = eeq * P_alphapt applied to the equilibrium evaporation, then floored at zero (initializations/iniclim.f90 l. 469 and l. 480-483, inside the P_codeetp == ETP_PT branch at l. 471-484; STICS emits history message 202 when the floor is applied). P_alphapt is a STICS station parameter, 1.26 by default, and it is the only place where the advective part of the evaporative demand is represented in this path: there is no vapour pressure deficit and no wind speed anywhere in the chain. The result is a potential evapotranspiration, not a reference-crop ET0; no plant height, LAI or canopy resistance enters it. Unlike the Penman path, this one is sensitive to the protocol ALPHA levels, by construction linearly so. AgMIP ET2 module code STPTXX.
    ShortDescription: Priestley-Taylor potential evapotranspiration, the STICS P_codeetp = 4 path: the equilibrium evaporation times alpha, floored at zero. AgMIP ET2 module code STPTXX.
    """

    cdef float potentialEvapotranspiration
    potentialEvapotranspiration=priestley_taylor_from_equilibrium(equilibriumEvaporation, alphaPT)
    return  potentialEvapotranspiration



#%%CyML Model End%%

def priestley_taylor_from_equilibrium(float equilibrium_evaporation,
         float alpha_pt):
    cdef float res_cyml 
    res_cyml=max(equilibrium_evaporation * alpha_pt, 0.0)
    return res_cyml



