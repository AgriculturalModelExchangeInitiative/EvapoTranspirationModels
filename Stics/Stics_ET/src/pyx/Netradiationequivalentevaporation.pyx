import numpy
from math import *

def model_netradiationequivalentevaporation(float netRadiation,
                                            float latentHeat):
    """
    Net radiation as equivalent evaporation
    Author: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    Reference: Allen R.G. et al. (1998) FAO Irrigation and Drainage Paper 56, eqn 20; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), path relative to stics/src/: utilities/climate/calceeq.f90 l. 35, where the division by 2.5 is embedded in the net radiation expression
    Institution: INRAE
    ExtendedDescription: One division, net radiation over the latent heat of vaporisation, turning an energy flux in MJ m-2 d-1 into the depth of water that flux would evaporate, in mm d-1. FAO-56 calls the result the equivalent evaporation and writes the division as the factor 0.408, which is 1 / 2.45; STICS embeds it in calceeq (utilities/climate/calceeq.f90 l. 35) with the constant 2.5, so 0.400, a 2 percent difference. This unit exists so that a composition can be driven by the AgMIP Wheat ET study 2 NETRAD column, which is given in MJ m-2 d-1, while the STICS Priestley-Taylor chain downstream consumes a water depth. Without it the division falls to the caller, where forgetting it does not fail but returns a potential evapotranspiration about 2.5 times too large. It is also the only place where the protocol LAMBDA level acts on that chain, the 2.5 MJ kg-1 of calceeq being replaced by the supplied value. Note that this is a unit conversion of one and the same quantity, not a change of formulation: it does not make a Brunt-based net radiation comparable with the Antonioletti and Brisson one that NetRadiationEquilibrium computes, which is a different number for a different reason.
    ShortDescription: Divides a net radiation by the latent heat of vaporisation, giving the equivalent evaporation in mm d-1.
    """

    cdef float netRadiationEquivalentEvaporation
    netRadiationEquivalentEvaporation=netRadiation / latentHeat
    return  netRadiationEquivalentEvaporation



