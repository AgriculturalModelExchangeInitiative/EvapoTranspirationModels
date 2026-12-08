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
    ExtendedDescription: Net radiation of the Priestley-Taylor path, in mm d-1 rather than MJ m-2 d-1: STICS divides by a hard-coded latent heat of 2.5 MJ kg-1 inside the expression itself, rnet = (Rg * (1 - albedo) * 0.72 - 0.9504) / 2.5, with the albedo set to 0.20 on the preceding line (utilities/climate/calceeq.f90 l. 29 and l. 35). The relationship is the regional one of Antonioletti and Brisson. Its net longwave term is the single constant 0.9504 MJ m-2 d-1: it does not depend on temperature, on humidity or on cloudiness, unlike the Brunt term that the STICS Penman path and most other AgMIP ET2 platforms use. That is the main structural difference to look at in the code comparison, and it is why this output cannot be replaced by the protocol NETRAD column or compared with it directly. The shortwave transmission 0.72 and the longwave constant are exposed as inputs so the comparison can probe them, as is the albedo for the ALBEDO levels; the defaults reproduce STICS. Note that the embedded 2.5 MJ kg-1 is not affected by a prescribed lambda.
    ShortDescription: Net radiation expressed directly as a water depth, after Antonioletti and Brisson, as STICS computes it in calceeq.f90. The net longwave loss is a constant here, which is the main structural difference from the Penman path.
    """

    cdef float netRadiationEquivalentEvaporation
    netRadiationEquivalentEvaporation=(globalRadiation * (1.0 - albedo) * transmissionCoefficient - netLongwaveConstant) / latentHeat
    return  netRadiationEquivalentEvaporation



