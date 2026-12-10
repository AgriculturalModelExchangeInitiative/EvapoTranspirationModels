import numpy
from math import *

def model_latentheatofvaporization(float meanTemperature,
                                   bool prescribeLatentHeat,
                                   float latentHeatPrescribed):
    """
    Latent heat of vaporisation
    Author: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 58 (L = (2500840 - 2358.6 * tmoy) * 1e-6)
    Institution: INRAE
    ExtendedDescription: Latent heat of vaporisation of water, in MJ kg-1. STICS computes it as the linear function of air temperature L = (2500840 - 2358.6 * T) * 1e-6 (utilities/climate/calpenman.f90 l. 58), so it is not a parameter there and cannot be set from an input file. The AgMIP ET2 sensitivity analysis nevertheless asks for lambda to be held at 2.45, 2.49 and 2.43 MJ kg-1, so this component exposes a boolean prescribeLatentHeat together with latentHeatPrescribed. The default is false, which reproduces native STICS exactly; a caller that wants a prescribed lambda must say so explicitly, and no lambda level is silently substituted. Note that overriding lambda here does not propagate to the psychrometric constant, which carries its own lumped latent heat in the literal 0.65, nor to the Priestley-Taylor net radiation, which divides by a hard-coded 2.5 MJ kg-1.
    ShortDescription: Latent heat of vaporisation of water, which STICS makes a linear function of air temperature. Setting prescribeLatentHeat imposes a fixed value instead, which is the only way to vary lambda in this formulation.
    """

    cdef float latentHeat
    cdef float LATENT_HEAT_AT_ZERO_CELSIUS = 2500840.0
    cdef float LATENT_HEAT_TEMPERATURE_SLOPE = 2358.6
    cdef float JOULE_TO_MEGAJOULE = 1.0e-6
    if prescribeLatentHeat:
        latentHeat=latentHeatPrescribed
    else:
        latentHeat=(LATENT_HEAT_AT_ZERO_CELSIUS - (LATENT_HEAT_TEMPERATURE_SLOPE * meanTemperature)) * JOULE_TO_MEGAJOULE
    return  latentHeat



