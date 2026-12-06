import numpy
from math import *

def model_netradiationequilibrium(float globalRadiation,
                                  float albedo,
                                  float latentHeat,
                                  float transmissionCoefficient,
                                  float netLongwaveConstant):
    """
    Net radiation for the equilibrium evaporation
    Author: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    Reference: Priestley C.H.B. & Taylor R.J. (1972) Mon. Weather Rev. 100, 81-92; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calceeq.f90 l. 35 (rnet = (rg * (1 - alb) * 0.72 - 0.9504) / 2.5), with alb = 0.20 set at l. 29
    Institution: INRAE
    ExtendedDescription: None
    ShortDescription: None
    """

    cdef float netRadiationEquivalentEvaporation
    netRadiationEquivalentEvaporation=(globalRadiation * (1.0 - albedo) * transmissionCoefficient - netLongwaveConstant) / latentHeat
    return  netRadiationEquivalentEvaporation



